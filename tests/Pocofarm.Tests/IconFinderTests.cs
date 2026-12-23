using Pocofarm.Platform;
using Pocofarm.Vision;

namespace Pocofarm.Tests;

public class BobberFarTests
{
    /// <summary>遠くの小さなウキは赤い棒が縦に 2 つに割れて写ることがあり、片方だけを拾うと位置が 12 画素飛んで偽の沈みになる。</summary>
    [Fact]
    public void 割れて写る遠くのウキを1つにつなぐ()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !Directory.Exists(Path.Combine(d.FullName, "tests", "fixtures"))) d = d.Parent;
        var f = Imaging.Load(Path.Combine(d!.FullName, "tests", "fixtures", "menu", "bobber_far_split.png"));
        var b = BobberDetector.Detect(f, scale: 953 / 1009.0);
        Assert.NotNull(b);
        Assert.InRange(b!.H, 18, 24);
    }

    /// <summary>雪景色の池ではウキの白玉が灰色(明るさ 70〜100)、赤い棒が暗い栗色になり、通常のしきい値では 1 つも見つからない。</summary>
    [Fact]
    public void 暗い場面用の探索は竿の縞をウキと取り違えない()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !Directory.Exists(Path.Combine(d.FullName, "tests", "fixtures"))) d = d.Parent;
        var f = Imaging.Load(Path.Combine(d!.FullName, "tests", "fixtures", "menu", "rod_stripes_dim.png"));
        Assert.Empty(BobberDetector.Candidates(f, p: BobberParams.Default.Dim()));
    }

    [Fact]
    public void 暗い雪景色のウキも見つける()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !Directory.Exists(Path.Combine(d.FullName, "tests", "fixtures"))) d = d.Parent;
        var f = Imaging.Load(Path.Combine(d!.FullName, "tests", "fixtures", "menu", "bobber_winter_dim.png"));
        var b = BobberDetector.OrDim(p => BobberDetector.Detect(f, p: p));
        Assert.NotNull(b);
        Assert.InRange(b!.X, 363, 383);
        Assert.InRange(b.Y, 298, 330);
    }

    /// <summary>水面に浮いたウキは棒の根元が広がって幅 14〜15 になる。暗い場面用の探索が幅 14 で切って、浮いたウキだけ見つからなかった。</summary>
    [Fact]
    public void 暗い雪景色で水面に浮いたウキを見つける()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !Directory.Exists(Path.Combine(d.FullName, "tests", "fixtures"))) d = d.Parent;
        var f = Imaging.Load(Path.Combine(d!.FullName, "tests", "fixtures", "menu", "bobber_winter_floating.png"));
        var b = BobberDetector.OrDim(p => BobberDetector.Detect(f, scale: 953 / 1009.0, p: p));
        Assert.NotNull(b);
        Assert.InRange(b!.X, 170, 182);
        Assert.InRange(b.Y, 92, 108);
    }
}

public class CameraCloseButtonTests
{
    /// <summary>カメラ UI の X ボタンを、背景の違う 2 つの画面から見つける(UI だけ閉じて配信を残す操作に使う)。</summary>
    [Theory]
    [InlineData("camera_ui_open_a.png", 0.224, 0.313)]
    [InlineData("camera_ui_open_b.png", 0.219, 0.305)]
    public void カメラUIのXボタンを見つける(string file, double x, double y)
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !Directory.Exists(Path.Combine(d.FullName, "tests", "fixtures"))) d = d.Parent;
        var f = Imaging.Load(Path.Combine(d!.FullName, "tests", "fixtures", "menu", file));
        var hit = IconFinder.Find(f, "ui_camera_close.png", (0, 0, 0.6, 0.6), 0.8);
        Assert.NotNull(hit);
        Assert.InRange(hit!.Value.X, x - 0.01, x + 0.01);
        Assert.InRange(hit.Value.Y, y - 0.01, y + 0.01);
    }
}
