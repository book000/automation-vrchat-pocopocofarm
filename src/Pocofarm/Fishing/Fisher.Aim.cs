using Pocofarm.Core;
using Pocofarm.Farm;
using Pocofarm.Ocr;
using Pocofarm.Platform;
using Pocofarm.Vision;

namespace Pocofarm.Fishing;

public sealed partial class Fisher
{
    /// <summary>「池の水に向けて投げよう」通知: 視線が池を向いておらず投げが空振りした。</summary>
    void AimError(Sighting s, Frame f)
    {
        castFailures++;
        RecordAttempt("cast_failed", s.Toast, f, null, $"視線が池を向いていない(連続{castFailures}回)");
        status.Set("message", castFailures >= cfg.CastFailAlertCount ? "投げが池に届いていません。視線を池に向けてください" : "");
        SetState(FishState.Cooldown, "aim_error");
        if (castFailures >= cfg.CastFailAlertCount)
        {
            tState = Now + CastFailBackoff();
            AlertCastFailures();
        }
        EscalateCastFailures();
    }

    /// <summary>連続失敗の待ち時間。3 回目から倍々に延ばし、<see cref="Config.CastFailPause"/> の 6 倍で頭打ちにする。</summary>
    double CastFailBackoff() => cfg.CastFailPause * Math.Min(6.0, 1 << Math.Min(3, Math.Max(0, castFailures - cfg.CastFailAlertCount)));

    /// <summary>
    /// 投げ失敗が続いたら、画面を見ていなくても気づけるよう通知する。失敗数が通知回数の倍数ごとの段階に上がるたびに 1 回ずつ通知し直す。
    /// </summary>
    void AlertCastFailures()
    {
        int tier = castFailures / Math.Max(1, cfg.CastFailAlertCount);
        if (tier <= alertedTier || AimRecoverDue || CastFailStopDue) return;      // 視点補正を試す前は通知しない(直れば通知は要らない。直らなければ補正のあとに通知する)
        alertedTier = tier;
        Notify.Toast("ぽこぽこファーム", $"投げが連続で失敗しています({castFailures}回)。視線を池に向けてください");
    }

    bool CastFailStopDue => cfg.CastFailStopCount > 0 && castFailures >= cfg.CastFailStopCount;

    /// <summary>連続失敗が止める回数に達したら、投げを止めて人の確認を待つ。</summary>
    void EscalateCastFailures()
    {
        if (CastFailStopDue && state != FishState.NeedsAttention)
            EnterNeedsAttention($"投げ失敗が{castFailures}回続いたため投げを止めました。視線を池に向けて、一時停止→再開してください");
    }

    /// <summary>連続失敗が閾値に達していて、この失敗数ではまだ視点補正を試していない。</summary>
    bool AimRecoverDue => cfg.AimRecover && !dryRun && aim.HasReference && (castFailures >= cfg.CastFailAlertCount && aimTriedFor < castFailures || MissStreakAimDue || FailureRateAimDue);

    /// <summary>
    /// 投げ失敗ではなく当たり見逃し・早すぎが続くときも、視点が上がって投げが木や看板に当たっているのが原因のことがある。
    /// 基準画面とのずれを測るだけなら害はない(ずれていなければ動かさない)ので、釣れない結果が 4 回続いたら 30 秒に 1 回まで測る。
    /// </summary>
    bool MissStreakAimDue => recorder.MissStreak >= cfg.CastFailAlertCount + 1 && aimTriedForMiss < recorder.MissStreak && Now - lastAimTryAt > AimRetryGap;

    /// <summary>
    /// 失敗が連続しなくても、直近 10 回のうち 3 回以上釣れていなければ視点ずれを疑って測る(遠い岸の葦や杭で、釣れたり釣れなかったりを繰り返す形)。
    /// 測るだけなら害はないので、30 秒に 1 回まで。
    /// </summary>
    bool FailureRateAimDue => FailureRateHigh && Now - lastAimTryAt > AimRetryGap;

    /// <summary>次に視点を測るまでの最短間隔[秒]。基準の場面が見つからなかった(立ち位置が変わった等)あとは、振り直しても直らないので長く空ける。</summary>
    double AimRetryGap => aimNoMatch ? 600 : 30;
    bool aimNoMatch;

    bool FailureRateHigh => aim.RecentFull && aim.RecentFailures >= 3;

    /// <summary>
    /// 視点が池からずれている疑い(連続失敗)があるとき、基準の画面との比較でマウスを動かして戻す。
    /// 補正の間だけ VRChat を前面にし、終わったら元のウィンドウとカーソル位置へ戻す。直ったら true。
    /// 直らなければ false を返し、呼び出し側は従来どおり通知と待ちに進む。
    /// </summary>
    bool TryAimRecover(Frame f)
    {
        aimTriedFor = castFailures; aimTriedForMiss = recorder.MissStreak; lastAimTryAt = Now;
        Log.Info($"[aim] 視点のずれを測ります(投げ失敗の連続={castFailures} 釣れない連続={recorder.MissStreak} 直近10回の失敗={aim.RecentFailures})");
        if (cap is not { } capture || !WinApi.IsAlive(hwnd)) return false;
        var prevFg = WinApi.ForegroundWindow();
        var cursor = WinApi.CursorPos();
        if (!WinApi.EnsureForeground(hwnd)) { Log.Warn("[aim] VRChat を前面にできないため視点補正を見送ります"); AlertCastFailures(); return false; }
        Frame? grab = null; long seen = 0;
        AimRecoverResult result;
        try
        {
            result = aim.Recover(f, (dx, dy) =>
            {
                WinApi.MouseMove(dx, dy);
                Thread.Sleep((int)(cfg.AimRecoverSettle * 1000));
                capture.CopyLatestTo(ref grab, ref seen);
                return grab is null ? null : ToWorkFrame(grab).Clone();     // 次の測定まで grab を書き換えられても崩れないよう複製
            }, () => control.Poll(), sweep: castFailures >= cfg.CastFailAlertCount || FailureRateHigh);      // 当たり見逃しだけが続くときは視点が合っていることが多いので、探して振り回さない
        }
        finally
        {
            WinApi.MoveCursor(cursor.X, cursor.Y);
            if (prevFg != 0 && prevFg != hwnd) WinApi.EnsureForeground(prevFg);
        }
        lastTick = Now;      // 補正に数秒かかるので、処理の途切れ(gap)と誤認させない
        aimNoMatch = result is AimRecoverResult.NoMatch or AimRecoverResult.GaveUp;
        if (aimNoMatch && FailureRateHigh)
        {
            // 視点ではなく立ち位置が変わった等で、基準の場面がそもそも画面に無い。マウスでは直せないので、原因を残して知らせる
            Log.Warn($"[aim] 基準の場面が画面に無いまま釣れない割合が高いです(直近10回の失敗={aim.RecentFailures})。立ち位置やカメラが変わった可能性があります");
            Notify.Toast("ぽこぽこファーム", "釣れない割合が高く、視点も基準と合いません。立ち位置が変わっていないか確認してください");
        }
        if (result == AimRecoverResult.Aligned)
        {
            castFailures = 0; alertedTier = 0;
            status.Set("message", "");
            SetState(FishState.Cooldown, "aim_recovered");
            return true;
        }
        AlertCastFailures();
        return false;
    }
    /// <summary>投げてもウキが着水しなかった(視線が池でない等)。</summary>
    void CastFailed(Frame f)
    {
        castFailures++;
        RecordAttempt("cast_failed", null, f, null, $"投げ後{cfg.CastTimeout:F0}秒でウキが静止せず(連続{castFailures}回) {dip.Diagnostics} 移動={castMoved} 武装={dip.Armed}",
            new() { ["trace"] = TraceTail(cfg.EvidenceTraceLength) });
        if (castFailures >= cfg.CastFailAlertCount)
        {
            status.Set("message", "投げに連続失敗: 視線が池を向いているか確認してください");
            AlertCastFailures();
        }
        SetState(FishState.Cooldown, "cast_failed");
        if (castFailures >= cfg.CastFailAlertCount) tState = Now + CastFailBackoff();
        dip = NewDip();
        EscalateCastFailures();
    }
}
