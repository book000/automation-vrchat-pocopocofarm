using Pocofarm.Core;
using Pocofarm.Farm;
using Pocofarm.Ocr;
using Pocofarm.Platform;
using Pocofarm.Vision;

namespace Pocofarm.Fishing;

public sealed partial class Fisher
{
    /// <summary>投げクリックを送って着水待ちへ。ウキが引く前の位置に残っていれば引けていないので投げない。</summary>
    void StartCast(double now, Bobber? b)
    {
        if (expectAway is { } ea && b is not null && Math.Abs(b.X - ea.X) < cfg.BobberNearPx * scale && Math.Abs(b.Y - ea.Y) < cfg.BobberNearPx * scale)
        {
            Log.Warn("引いたはずなのにウキが水中の元位置にある。投げずに当たり待ちへ戻る");
            events.Write("desync", ("note", "reel_ineffective"), ("pos", new[] { ea.X, ea.Y }));
            expectAway = null;
            dip = NewDip();
            castOrigin = null;
            startupAdopt = true;
            pecks = 0;
            SetState(FishState.CastWait, "引き未反映→再静止待ち");
            return;
        }
        if (!Click(ClickKind.Cast)) return;
        lastCastClickAt = Now;
        if (cur is { } pf) preCast = pf.CopyInto(ref preCastBuf);
        RememberDecoys(b);
        castFrom = b is null ? null : (b.X, b.Y);
        castDt = Now - lastReelAt;
        expectAway = null;
        dip = NewDip();
        pecks = 0;
        castOrigin = null;
        castMoved = false;
        castLastSeen = Now;
        SetState(FishState.CastWait, "投げクリック送信");
    }
    /// <summary>ウキが静止して当たり待ち態勢に入ったとき。投げの成否を確認する。</summary>
    void OnArmed(double now)
    {
        tArmed = now;
        castFailures = 0; alertedTier = 0;
        castVerified = castVerified || castMoved;
        if (castVerified) unverifiedWait = cfg.UnverifiedWait;
        startupAdopt = false;
        SetState(FishState.WaitBite, $"ウキ静止 base={dip.BaseY:F0}");
        anchorPos = lastPos;
        Log.Info($"ウキ静止を確認 (x,y)={lastPos} 幅={dip.BaseW:F0}");
        armedSeen = null;
        if (cur is { } lf && lastPos is { } lp)
        {
            var (lr, ld, lg) = RodLine(lf, lp.X, lp.Y);
            Log.Info($"[line] 糸の一致率={lr:F2} 角度={ld} 竿先と整合={lg}");
            armedSeen = (lp.X, lp.Y, lg ? lr : 0, (int)Math.Round(dip.BaseW));
            // 判定手法の比較検証用の計測(判定には使わない)。後から試行の結果と突き合わせて、どの特徴が本物を見分けるかを調べる
            var (cm, cf) = preCast is { } pc ? BobberLine.Change(lf, pc, lp.X, lp.Y, scale) : (-1, -1);
            var land = LearnedLanding(lf);
            events.Write("arm_features", ("x", lp.X), ("y", lp.Y), ("w", (int)Math.Round(dip.BaseW)), ("ratio", Math.Round(lr, 2)), ("deg", ld), ("geom", lg),
                ("chg_mean", Math.Round(cm, 1)), ("chg_frac", Math.Round(cf, 3)), ("land_dx", land is { } l ? lp.X - l.X : 9999), ("land_dy", land is { } l2 ? lp.Y - l2.Y : 9999),
                ("moved", castMoved), ("cast_to_armed", Math.Round(now - lastCastClickAt, 2)));
        }
        if (castDt >= 0) { Log.Info($"[castlock] dt={castDt:F2} ok"); tuner.OnCastSucceeded(castDt); castDt = -1; }
    }

    /// <summary>引きクリックを送り、結果待ちに入る。</summary>
    void DoReel(double now, Frame f, string why)
    {
        var pos = lastPos;
        if (!Click(ClickKind.Reel)) return;
        double tClick = Now;
        lastReelAt = tClick;
        expectAway = pos;
        attempt = new Attempt(events.NextAttempt(), now, tClick, pos, pecks)
        {
            Trace = trace.TakeLast(cfg.AttemptTraceLength).Select(x => new[] { Math.Round(x.T, 2), x.Y, (double)x.W }).ToList(),
            FrameClick = FramePool.RentCopy(f),
            TArmed = tArmed,
            BaseW = dip.BaseW,
            TCast = lastCastClickAt,
        };
        SetState(FishState.ResultWait, why);
    }
    void Step(double now, Frame f, Bobber? b, bool fresh)
    {
        switch (state)
        {
            case FishState.Cooldown:
                {
                    control.SafePoint();      // 結果の確定後などで、予約された一時停止があればここで止める
                    double wait = recorder.SessionAttempts > 0 ? cfg.RecastDelay : 0.5;
                    // ゲームは直前の引き(釣果)から約 1.8 秒は投げを受け付けない。結果の確定が早いと RecastDelay だけでは足りないので、引きクリックからも数える
                    if (fresh && ++learnTick % 8 == 0) LearnDecoys(f, b);
                    if (AimRecoverDue && TryAimRecover(f)) break;      // 連続失敗の原因が視点のずれなら、通知より先に自分で直す
                    if (now - tState >= wait && now - lastReelAt >= tuner.ReelToCast && now - recorder.LastCaughtAt >= cfg.AfterCatchCastMin && !StartupProbe(now, b)) StartCast(now, b);
                    break;
                }
            case FishState.CastWait:
                {
                    if (b is not null) castLastSeen = now;
                    if (b is not null && !startupAdopt && fresh)
                    {
                        if (castOrigin is null) castOrigin = (b.X, b.Y);      // 投げ後に最初に見えた位置を起点にする
                        else if (!castMoved && Math.Abs(b.X - castOrigin.Value.X) + Math.Abs(b.Y - castOrigin.Value.Y) > cfg.CastMovedPx * scale) castMoved = true;
                    }
                    dip.Anchored = b is not null && anchorPos is { } ap && Math.Abs(b.X - ap.X) <= cfg.BobberNearPx * scale * 2 && Math.Abs(b.Y - ap.Y) <= cfg.BobberNearPx * scale * 2;
                    if (fresh || b is null) dip.Update(now, b);
                    // 低 fps だと最初に見えた時点で着水済みで動きを観測できないので、投げから一定時間たった静止も着水とみなす(未確認扱いで当たり待ちに入る)
                    // 静止の基準位置と今のウキ位置が大きくずれているのは、別の候補(手・他人のウキ)で静止を判定してしまったとき。そのまま当たり待ちに入ると、本物の出現が「沈み」になって早引きする
                    if (dip.Armed && b is not null && Math.Abs(b.Y - dip.BaseY) > cfg.BobberNearPx * scale) { Log.Info($"静止の基準 y={dip.BaseY:F0} と現在位置 y={b.Y} がずれているので静止判定をやり直します"); dip = NewDip(); }
                    // 着水前に竿先から垂れた細い部分(赤い棒だけ・幅が狭い)は、静止して見えても着水したウキではない。着水して玉が見える(幅が広がる)まで待つ。
                    // 実績では、静止が確認された幅が基準未満の試行はほぼ全部が失敗だった(落ちる瞬間の消失を「沈み」と数えて早引きになる)。ただし最後の数秒は、遠くて小さいだけの場合に備えて受け入れる
                    if (dip.Armed && b is not null && !startupAdopt && b.W < cfg.ArmMinWidth * scale && now - tState < cfg.CastTimeout - 2)
                    {
                        Log.Info($"静止したウキの幅 {b.W} が狭いので、着水前の垂れ下がりとみなして着水を待ちます (x,y)=({b.X},{b.Y})");
                        dip = NewDip();
                        break;
                    }
                    if (dip.Armed && (castMoved || startupAdopt || now - tState > cfg.CastSettleFallback))
                    {
                        // 竿先にぶら下がったウキは着水していない。投げのクリックが効かなかったので撮り直して投げ直す
                        // 投げる前のウキ位置から動かないまま静止したなら、投げが効いていない(幅は視点で変わるので使わない)
                        bool stayedAtTip = !castMoved && !startupAdopt && b is not null && castFrom is { } cf
                            && Math.Abs(b.X - cf.X) <= cfg.BobberNearPx * scale && Math.Abs(b.Y - cf.Y) <= cfg.BobberNearPx * scale;
                        if (stayedAtTip)
                        {
                            Log.Warn($"ウキが竿先に残っています(幅={dip.BaseW:F0})。投げが不発だったので投げ直します");
                            castFailures++;
                            if (castDt >= 0) { Log.Info($"[castlock] dt={castDt:F2} fail"); tuner.OnCastFailed(castDt); castDt = -1; }
                            RecordAttempt("cast_failed", null, f, null, $"投げが不発(ウキが竿先に残った・連続{castFailures}回)");
                            SetState(FishState.Cooldown, "cast_failed");
                            dip = NewDip();
                            // 待ち時間では直らない連続の不発(視線のずれなど)は、間隔を空けて、気づけるよう通知する
                            if (castFailures >= cfg.CastFailAlertCount)
                            {
                                status.Set("message", "投げが池に届いていません。視線を池に向けてください");
                                tState = Now + CastFailBackoff();
                                AlertCastFailures();
                            }
                            EscalateCastFailures();
                            return;
                        }
                        // 投げは視線の先へ飛ぶので、釣れた実績の着水位置から大きく外れた所で静止した物は、背景の赤白や岸などの偽物のことが多い。
                        // 本物を探し直すため除外する(外れる判定が続くなら視点が変わったとみなして受け入れ、釣れた位置の学習をやり直す)
                        if (b is not null && landingRejects < cfg.LandingRejectMax && (!RodLine(f, b.X, b.Y).Geom || (OffLanding(f, b) && !HasRodLine(f, b))))
                        {
                            landingRejects++;
                            Log.Info($"静止した物 ({b.X},{b.Y}) は釣れた着水位置から離れているので、ウキではないとして探し直します({landingRejects}/{cfg.LandingRejectMax})");
                            MarkDecoy((b.X, b.Y), force: true);
                            dip = NewDip();
                            return;
                        }
                        OnArmed(now);
                        return;
                    }
                    if (expectAway is { } ea && b is not null && !startupAdopt && now - tState > cfg.ReelIneffectiveSeconds
                        && Math.Abs(b.X - ea.X) < cfg.BobberNearPx * scale && Math.Abs(b.Y - ea.Y) < cfg.BobberNearPx * scale)
                    {
                        Log.Warn("ウキが引く前の位置から動かない。引けていなかったので当たり待ちへ戻る");
                        events.Write("desync", ("note", "reel_ineffective_inplace"), ("pos", new[] { ea.X, ea.Y }));
                        expectAway = null; startupAdopt = true;
                        return;
                    }
                    if (now - tState > cfg.CastTimeout || (!startupAdopt && now - castLastSeen > cfg.CastLostSeconds)) CastFailed(f);
                    break;
                }
            case FishState.WaitBite:
                {
                    int suppressed = dip.SuppressedLost;
                    var ev = fresh || b is null ? dip.Update(now, b) : null;
                    if (dip.SuppressedLost != suppressed)
                        events.Write("lost_dip", ("accepted", false), ("trace", TraceTail(cfg.LostDipGuardFrames)));
                    if (ev == "dip")
                    {
                        pecks++;
                        // 記録(同期のファイル書き込み)は引くクリックの後ろへ回す。間に挟むと逃げられる確率が上がる反応遅延の裾になる
                        if (pecks >= tuner.PecksToReel) DoReel(now, f, $"沈み{pecks}回目で引く");
                        // ウキを見失っただけの沈み(早引きの原因になりうる)は、直前の見え方を後から調べられるよう残す
                        if (b is null) events.Write("lost_dip", ("accepted", true), ("trace", TraceTail(cfg.LostDipGuardFrames)));
                        Log.Info($"沈み検出 #{pecks} (y={(b is null ? "lost" : b.Y.ToString())})");
                    }
                    else if (now - tArmed > (castVerified ? tuner.BiteTimeout() : unverifiedWait)) NoBite(now, f);
                    break;
                }
            case FishState.ResultWait:
                if (attempt is null) SetState(FishState.Cooldown, "result_lost");      // 確定処理中の例外で試行が外れた
                else FinishResult(now, f);
                break;
            case FishState.NeedsAttention:
                break;      // 人が確認するまで投げない(一時停止→再開で解除)
        }
    }

    /// <summary>竿先へ伸びる糸がはっきり見える候補は自分のウキ。着水位置の実績から外れていても(視点が変わった後など)除外しない。</summary>
    bool HasRodLine(Frame f, Bobber b)
    {
        var (ratio, deg, geom) = RodLine(f, b.X, b.Y);
        bool line = geom && ratio >= cfg.RodLineMinRatio;
        Log.Info($"[line] 候補 ({b.X},{b.Y}) 糸の一致率={ratio:F2} 角度={deg} 竿先と整合={geom} -> {(line ? "糸あり" : "糸なし")}");
        return line;
    }

    /// <summary>
    /// 糸の一致率と角度に、竿先の方向と合っているか(Geom)を足す。自分のウキの糸は竿先へ伸びるので、
    /// ウキが竿先より十分下にあり、糸の角度が竿先を向く角度に近いはず。背景の線(角度が合わない)や竿先より上の物を退ける。
    /// </summary>
    (double Ratio, int Deg, bool Geom) RodLine(Frame f, int x, int y)
    {
        var (ratio, deg) = BobberLine.Score(f, x, y, scale);
        double tx = cfg.RodTipX * f.Width, ty = cfg.RodTipY * f.Height;
        bool geom = y - ty >= cfg.RodTipMinDrop * scale
            && Math.Abs(deg - Math.Atan2(tx - x, y - ty) * 180 / Math.PI) <= cfg.RodLineAngleTol;
        return (ratio, deg, geom);
    }

    /// <summary>起動直後は既存ウキが水中か空中か分からない。見えていれば確認クリックで判定する。</summary>
    bool StartupProbe(double now, Bobber? b)
    {
        if (!startupAdopt || recorder.SessionAttempts > 0 || b is null) return false;
        if (now - tState < cfg.ProbeWatchSeconds) return true;           // 起動直後はウキの様子を見る
        startupAdopt = false;
        Log.Info("起動時にウキが見えているため、確認クリックで水中/空中を判定します");
        tArmed = now;
        NoBite(now, cur ?? frame!);
        return true;
    }
    /// <summary>長時間当たりがない/検出できない。確認クリックを送り、結果で水中だったか空中だったかを判断する。</summary>
    void NoBite(double now, Frame f)
    {
        Log.Info("確認クリックを送ります(当たりなし/起動直後)");
        var pos = lastPos;
        if (!Click(ClickKind.Probe)) return;
        double t = Now;
        lastReelAt = t;
        expectAway = pos;
        attempt = new Attempt(events.NextAttempt(), t, t, pos, pecks)
        {
            Probe = true,
            Trace = trace.TakeLast(cfg.AttemptTraceLength).Select(x => new[] { Math.Round(x.T, 2), x.Y, (double)x.W }).ToList(),
        };
        SetState(FishState.ResultWait, "当たりなし確認クリック");
    }
}
