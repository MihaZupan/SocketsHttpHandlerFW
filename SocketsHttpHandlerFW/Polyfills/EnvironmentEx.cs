namespace System
{
    internal static class EnvironmentEx
    {
        public static long TickCount64
        {
            get
            {
                return DateTime.UtcNow.Ticks / TimeSpan.TicksPerMillisecond;
            }
        }
    }
}
