using System.Numerics;
using System.Text;

public static class AdventOfCode2026Extensions
{
    extension<T>(T a) where T : IBinaryInteger<T>
    {
        public T Gcd(T b)
        {
            T x = T.Abs(a);
            T y = T.Abs(b);

            while (y != T.Zero)
            {
                T remainder = x % y;
                x = y;
                y = remainder;
            }

            return x;
        }

        public T Lcm(T b)
        {
            if (a == T.Zero || b == T.Zero)
                return T.Zero;

            T absA = T.Abs(a);
            T absB = T.Abs(b);
            return checked((absA / absA.Gcd(absB)) * absB);
        }
    }

    public static void PrintOn2DGrid(int rows, int cols, HashSet<Point> points, TextWriter tw)
    {
        for (int r = 0; r < rows; r++)
        {
            StringBuilder sb = new();
            for (int c = 0; c < cols; c++)
            {
                sb.Append(points.Contains(new(r, c)) ? 'X' : ' ');
            }

            tw.WriteLine(sb.ToString());
        }
    }
}

public record struct Point(int row, int col);
