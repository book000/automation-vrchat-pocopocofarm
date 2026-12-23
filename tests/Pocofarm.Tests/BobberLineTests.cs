using Pocofarm.Core;
using Pocofarm.Vision;

namespace Pocofarm.Tests;

public class BobberLineTests
{
    /// <summary>ウキの真上へ伸びる細い暗線は高い一致率になり、線の無い背景は低い。</summary>
    [Fact]
    public void ThinDarkLineAboveBobberIsDetected()
    {
        var f = new Frame(400, 300);
        f.Fill(0, 0, 400, 300, 200, 200, 200);
        var plain = BobberLine.Score(f, 200, 250);
        for (int y = 20; y < 240; y++) f.Set(200, y, 40, 40, 40);
        var line = BobberLine.Score(f, 200, 250);
        Assert.True(line.Ratio >= 0.8);
        Assert.True(plain.Ratio < 0.2);
    }
}
