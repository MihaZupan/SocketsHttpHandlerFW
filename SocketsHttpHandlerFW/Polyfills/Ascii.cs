using System.Diagnostics;

namespace System.Text
{
    internal static class Ascii
    {
        public static bool IsValid(this string value)
        {
            return IsValid(value.AsSpan());
        }

        public static bool IsValid(this ReadOnlySpan<char> value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] > 127)
                {
                    return false;
                }
            }

            return true;
        }

        public static bool Equals(ReadOnlySpan<byte> left, string right)
        {
            if (left.Length != right.Length)
            {
                return false;
            }

            for (int i = 0; i < left.Length; i++)
            {
                if (left[i] != right[i])
                {
                    return false;
                }
            }
            return true;
        }

        public static bool EqualsIgnoreCase(ReadOnlySpan<byte> left, string right)
        {
            Debug.Assert(IsValid(right));

            if (left.Length != right.Length)
            {
                return false;
            }

            for (int i = 0; i < left.Length; i++)
            {
                byte b = left[i];
                char c = right[i];

                if (b == c)
                {
                    continue;
                }

                b |= 0x20;

                if (!(b >= 'a' && b <= 'z' && b == (c | 0x20)))
                {
                    return false;
                }
            }
            return true;
        }
    }
}