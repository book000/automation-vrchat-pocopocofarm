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

    /// <summary>
    /// (x, y) の周りが、基準フレーム(投げる直前)からどれだけ変わったか。自分のウキは投げた後に現れるので大きく変わり、
    /// 投げる前から静止していた物(他人のウキ・UI・波紋)は変わらない。平均輝度差と、輝度差 25 超の画素の割合を返す。
    /// </summary>
    public static (double Mean, double Frac) Change(Frame now, Frame before, int x, int y, double scale = 1.0)
    {
        if (now.Width != before.Width || now.Height != before.Height) return (-1, -1);
        int r = Math.Max(4, (int)(14 * scale));
        long sum = 0; int n = 0, big = 0;
        for (int py = Math.Max(0, y - r); py < Math.Min(now.Height, y + r); py++)
            for (int px = Math.Max(0, x - r); px < Math.Min(now.Width, x + r); px++)
            {
                int d = Math.Abs(L(now, px, py) - L(before, px, py));
                sum += d; n++;
                if (d > 25) big++;
            }
        return n == 0 ? (-1, -1) : ((double)sum / n, (double)big / n);
    }

    static int L(Frame f, int x, int y)
    {
        int i = (y * f.Width + x) * 4;
        return (f.Data[i] + f.Data[i + 1] * 2 + f.Data[i + 2]) >> 2;
    }
}
