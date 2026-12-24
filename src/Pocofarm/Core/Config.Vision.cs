namespace Pocofarm.Core;

/// <summary>ウキ・沈みの検出に関する設定。</summary>
public sealed partial class Config
{
    [Desc("ウキを探す範囲 [左, 上, 右, 下](画面比率)", true)] public double[] BobberRoi { get; set; } = [0.05, 0.08, 0.90, 0.75];
    [Desc("ウキ検出から除外する範囲(画面比率の矩形の配列)", true)] public double[][] ExcludeRois { get; set; } = [[0.77, 0.0, 1.0, 0.36], [0.0, 0.0, 0.17, 0.12]];

    [Desc("ウキの赤: 最小の彩度(0〜255)")] public int BobberRedMinSaturation { get; set; } = 100;
    [Desc("ウキの赤: 最小の明るさ(0〜255)")] public int BobberRedMinValue { get; set; } = 70;
    [Desc("ウキの赤: 色相の上限(0〜179、赤は両端にまたがる)")] public int BobberRedHueMax { get; set; } = 8;
    [Desc("ウキの赤: 色相の下限(0〜179)")] public int BobberRedHueMin { get; set; } = 172;
    [Desc("ウキの白: 彩度の上限(0〜255)")] public double BobberWhiteSatLimit { get; set; } = 45.5;
    [Desc("ウキの白: 最小の明るさ(0〜255)")] public int BobberWhiteMinValue { get; set; } = 140;
    [Desc("ウキの赤い棒の最小面積[px²](基準解像度)")] public double BobberMinArea { get; set; } = 8;
    [Desc("ウキの赤い棒の最大幅[px](基準解像度)")] public double BobberMaxWidth { get; set; } = 28;
    [Desc("ウキの赤い棒の最大高さ[px](基準解像度)")] public double BobberMaxHeight { get; set; } = 60;
    [Desc("ウキの赤い棒の最小高さ[px](基準解像度)")] public double BobberMinHeight { get; set; } = 5;
    [Desc("ウキの赤い棒の最小の縦横比(高さ÷幅)")] public double BobberMinAspect { get; set; } = 0.9;
    [Desc("ウキの白玉の最小面積[px²](基準解像度)")] public double BobberMinWhite { get; set; } = 15;
    [Desc("ウキの白玉を棒の下へ探す最小の距離[px](基準解像度)")] public double BobberWhiteReachMin { get; set; } = 22;
    [Desc("ウキの白玉を探す距離に棒の高さへ足す余裕[px](基準解像度)")] public double BobberWhiteReachPad { get; set; } = 10;
    [Desc("ウキの白玉を探す左右の余裕[px](基準解像度)")] public double BobberWhiteSidePad { get; set; } = 8;
    [Desc("ウキの白玉を探す範囲の上端を棒の下端から食い込ませる量[px](基準解像度)")] public double BobberWhiteTopPad { get; set; } = 3;
    [Desc("白玉の重心が棒の中心からずれてよい最小の距離[px](基準解像度。棒の幅の方が大きければそちら)")] public double BobberWhiteCenterTol { get; set; } = 6;

    [Desc("沈みと判定するウキの下がり量(幅に対する比)", true)] public double DipRatio { get; set; } = 0.45;
    [Desc("沈みと判定する最小の下がり量[px](基準解像度)", true)] public double DipMinPx { get; set; } = 4.0;
    [Desc("沈みと判定する連続フレーム数", true)] public int DipFrames { get; set; } = 2;
    [Desc("ウキが見えなくなって沈みとみなす秒数", true)] public double LostSecondsAsDip { get; set; } = 0.12;
    [Desc("ウキが静止したとみなす秒数", true)] public double SettleSeconds { get; set; } = 0.5;
    [Desc("静止とみなす上下の揺れ幅[px](基準解像度)", true)] public double SettleRangePx { get; set; } = 4.0;
    [Desc("静止判定の窓の下限(フレーム間隔の何倍か。低 fps で窓が短すぎないように)")] public double SettleFrames { get; set; } = 3.2;
    [Desc("直近の静止位置の近くでの静止判定の窓の下限(フレーム間隔の何倍か)")] public double SettleFramesAnchored { get; set; } = 2.2;
    [Desc("直近の静止位置の近くでは、静止判定の秒数をこの倍率に縮める")] public double AnchoredSettleScale { get; set; } = 0.6;
    [Desc("静止判定の窓の中で、中央値の近くに集まっているべきフレームの割合")] public double SettleInlierRatio { get; set; } = 0.8;
    [Desc("当たり待ち中にウキの基準位置が通常の揺れへ追従する速さ(1 秒あたり)")] public double DipFollowRate { get; set; } = 0.9;
    [Desc("静止位置から横にこの距離[px](基準解像度)以上離れた物体は、ウキではないとして無視する(ウキ幅の倍数と大きい方)")] public double DipMaxLateralPx { get; set; } = 40;
    [Desc("静止位置から横にウキ幅のこの倍数以上離れた物体は、ウキではないとして無視する")] public double DipMaxLateralWidths { get; set; } = 4;

    [Desc("ウキが元の位置から動いたとみなす距離[px](基準解像度)")] public double CastMovedPx { get; set; } = 40;
    [Desc("投げる前から見えていたウキ候補(他人のウキ)を、投げ後の探索から除く範囲の余白[px](基準解像度)")] public double BobberDecoyPad { get; set; } = 30;
    [Desc("追跡中のウキ候補より本物らしい物がないか、画面全体を探し直すフレーム間隔")] public int BobberAuditFrames { get; set; } = 24;
    [Desc("画面の高さがこの値の 2 倍以上(4K など)のとき、整数倍に縮めてから検出・OCR する基準の高さ。解像度が違っても同じ調子で動かし、処理も軽くする")] public int WorkHeight { get; set; } = 1080;
    [Desc("投げる前から見えていたウキ候補(他人のウキ・アバターの赤白)の位置を覚えておく秒数。映ったり消えたりする物も投げ後に除くため")] public double BobberDecoyKeepSeconds { get; set; } = 120;
    [Desc("ウキ候補の位置を覚える升目の大きさ(基準解像度の画素)")] public double BobberDecoyCell { get; set; } = 40;
    [Desc("画面全体の候補の点数が追跡中の候補のこの倍率を超えたら、そちらへ乗り換える")] public double BobberSwitchRatio { get; set; } = 1.5;
    [Desc("釣れた実績の着水位置からこの距離[px](基準解像度)を超えて離れた所で静止した物は、ウキではない可能性が高いとして探し直す")] public double LandingPriorPx { get; set; } = 100;
    [Desc("着水位置から外れた静止物を続けて退けてよい回数。これを超えたら視点が変わったとみなして受け入れる(釣れるとやり直し)")] public int LandingRejectMax { get; set; } = 3;
    [Desc("当たり待ちでウキを探す範囲の半径(ウキが元の位置に残っているとみなす距離 bobber_near_px の何倍か)。沈みでウキが動く量より少し広く、背景の赤白を拾わない狭さにする")] public double BobberLockRadius { get; set; } = 3.0;
    [Desc("当たり待ちで静止位置の近くにウキが見えなくても、画面全体を探し直さず「見えない」のままにするフレーム数(これを超えたら従来どおり全体を探す)")] public int BobberLockLostFrames { get; set; } = 30;
    [Desc("ウキが元の位置に残っているとみなす距離[px](基準解像度)")] public double BobberNearPx { get; set; } = 15;
    [Desc("静止したウキを着水済みとして受け入れる最小の幅[px](基準解像度)。これより狭いのは着水前に垂れ下がった赤い棒とみなして待つ")] public double ArmMinWidth { get; set; } = 8;
    [Desc("竿先の位置(画面の幅に対する比)。糸の角度が竿先を向いているかの確認に使う")] public double RodTipX { get; set; } = 0.52;
    [Desc("竿先の位置(画面の高さに対する比)")] public double RodTipY { get; set; } = 0.20;
    [Desc("ウキが竿先よりこれ以上(基準解像度の px)下にあるときだけ、自分のウキとみなす")] public double RodTipMinDrop { get; set; } = 20;
    [Desc("糸の角度が竿先を向く角度からこの度数を超えてずれた候補は、背景の線として退ける")] public double RodLineAngleTol { get; set; } = 12;
    [Desc("竿先への糸が見えるとみなす一致率(0〜1)。糸が見える候補は着水位置の実績から外れていても除外しない")] public double RodLineMinRatio { get; set; } = 0.5;
    [Desc("ウキが竿先に残っているとみなす幅[px](基準解像度)")] public double RodTipBobberWidth { get; set; } = 15;
    [Desc("視点が動いたとみなす画面の変化量", true)] public double ViewMotionThreshold { get; set; } = 1.2;
    [Desc("視点が動いた後、動き中とみなし続ける秒数", true)] public double ViewMotionHold { get; set; } = 0.7;
}
