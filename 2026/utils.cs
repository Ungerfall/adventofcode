using System.Numerics;

public static class BinaryIntegerExtensions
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
}
