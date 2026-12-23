using Pocofarm.Core;

namespace Pocofarm.Vision;

/// <summary>ウキから竿先へ伸びる細い糸の見え方を測る(計測用。判定にはまだ使わない)。</summary>
public static class BobberLine
{
    /// <summary>ウキの上へ向かう細い暗線の、最もそれらしい角度での一致率(0〜1)と角度[度]を返す。</summary>
    public static (double Ratio, int Deg) Score(Frame f, int x, int y, double scale = 1.0)
    {
        int len = (int)(120 * scale), skip = (int)(8 * scale);
        (double Ratio, int Deg) best = (0, 0);
        for (int deg = -30; deg <= 30; deg += 3)
        {
            double t = deg * Math.PI / 180;
            int hit = 0, n = 0;
            for (int d = skip; d < len; d += 2)
            {
                int px = (int)Math.Round(x + d * Math.Sin(t)), py = (int)Math.Round(y - d * Math.Cos(t));
                if (px < 6 || px >= f.Width - 6 || py < 0 || py >= f.Height) break;
                n++;
                int c = Math.Min(Math.Min(L(f, px - 1, py), L(f, px, py)), L(f, px + 1, py));
                int side = (L(f, px - 5, py) + L(f, px + 5, py)) / 2;
                if (side - c >= 8) hit++;
            }
            if (n >= 20 && (double)hit / n > best.Ratio) best = ((double)hit / n, deg);
        }
        return best;
    }

    static int L(Frame f, int x, int y)
    {
        int i = (y * f.Width + x) * 4;
        return (f.Data[i] + f.Data[i + 1] * 2 + f.Data[i + 2]) >> 2;
    }
}
