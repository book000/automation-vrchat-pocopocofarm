using Pocofarm.Core;
using Pocofarm.Farm;
using Pocofarm.Platform;

namespace Pocofarm.Cli;

/// <summary>
/// カメラ活用の実験用。カメラを開いて配信し、data/poc/pose.txt(x y z pitch yaw roll zoom)が書き換わるたびに
/// その位置へ動かして data/poc/shot_N.png に保存する。data/poc/stop を置くか --seconds で終わる。
/// </summary>
public static class CameraPoc
{
    public static int Run(string[] args)
    {
        var paths = CliArgs.Paths(args);
        var cfg = Config.LoadSafe(paths.ConfigFile);
        var dir = Path.Combine(paths.Data, "poc");
        Directory.CreateDirectory(dir);
        var stop = Path.Combine(dir, "stop");
        File.Delete(stop);
        var poseFile = Path.Combine(dir, "pose.txt");
        int seconds = int.TryParse(CliArgs.Get(args, "--seconds"), out var s) ? s : 600;
        return RunAsync(cfg, dir, poseFile, stop, seconds, args.Contains("--attach")).GetAwaiter().GetResult();
    }

    static async Task<int> RunAsync(Config cfg, string dir, string poseFile, string stop, int seconds, bool attach)
    {
        // --attach: 手動で開いたカメラをそのまま使う(メニュー操作の自動化が効かないとき用)
        if (!attach && await SpoutCamera.OpenAsync(cfg) is { } err) { Console.WriteLine("カメラを開けません: " + err); return 1; }
        using var rx = new SpoutReceiver();
        try
        {
            Osc.SetStreaming(true, cfg.OscPort);
            for (int i = 0; i < 40 && !SpoutCamera.IsStreaming(); i++) await Task.Delay(250);
            var last = DateTime.MinValue;
            int n = 0;
            var end = DateTime.UtcNow.AddSeconds(seconds);
            while (DateTime.UtcNow < end && !File.Exists(stop))
            {
                await Task.Delay(300);
                if (!File.Exists(poseFile) || File.GetLastWriteTimeUtc(poseFile) == last) continue;
                last = File.GetLastWriteTimeUtc(poseFile);
                var text = File.ReadAllText(poseFile).Trim();
                if (text == "close")
                {
                    Osc.SetMode(0, cfg.OscPort);
                    await Task.Delay(1500);
                    Console.WriteLine("Mode 0 を送りました。配信中=" + SpoutCamera.IsStreaming());
                    var cf = rx.Grab(cfg.SpoutSender, out var ce);
                    if (cf is null) { Console.WriteLine("取得できません: " + ce); continue; }
                    var cpath = Path.Combine(dir, $"shot_{++n}.png");
                    Imaging.SavePng(cf, cpath);
                    Console.WriteLine($"{cpath} {cf.Width}x{cf.Height}");
                    continue;
                }
                if (text.StartsWith("click ", StringComparison.Ordinal))
                {
                    // 実験用: VRChat のクライアント領域の比率(rx ry)をクリックする
                    var xy = text[6..].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x => double.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                    var hwnd = WinApi.FindWindow(cfg.WindowTitle);
                    if (hwnd == 0 || xy.Length != 2 || !WinApi.EnsureForeground(hwnd)) { Console.WriteLine("click できません"); continue; }
                    var g = WinApi.Geometry(hwnd);
                    WinApi.ClickAt(g.Left + (int)(g.Width * xy[0]), g.Top + (int)(g.Height * xy[1]));
                    await Task.Delay(1200);
                    var kf = rx.Grab(cfg.SpoutSender, out _);
                    var kp = Path.Combine(dir, $"shot_{++n}.png");
                    if (kf is not null) Imaging.SavePng(kf, kp);
                    Console.WriteLine($"click {xy[0]:F3} {xy[1]:F3} → {kp}");
                    continue;
                }
                var v = text.Split([' ', ',', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                if (v.Length != 7) { Console.WriteLine("pose.txt は 7 個の数値が必要です"); continue; }
                Osc.SetPose(v[..6], cfg.OscPort);
                Osc.SetZoom(v[6], cfg.OscPort);
                await Task.Delay(1500);
                var f = rx.Grab(cfg.SpoutSender, out var e);
                var path = Path.Combine(dir, $"shot_{++n}.png");
                if (f is null) { Console.WriteLine("取得できません: " + e); continue; }
                Imaging.SavePng(f, path);
                Console.WriteLine($"{path} {f.Width}x{f.Height}");
            }
            return 0;
        }
        finally
        {
            if (!attach) await SpoutCamera.CloseAsync(cfg);      // 手で開いたカメラ・配信は閉じずにそのまま残す
        }
    }
}
