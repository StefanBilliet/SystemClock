using System;
using System.Threading;

namespace SystemClock
{
    public static class Clock
    {
        private static readonly AsyncLocal<Func<DateTimeOffset>> NowProvider = new();

        public static DateTimeOffset Now => NowProvider.Value?.Invoke() ?? DateTimeOffset.Now;

        public static DateTimeOffset UtcNow => Now.ToUniversalTime();
        
        /// <summary>
        /// Sets a fixed (deterministic) time for the current thread to return by <see cref="Clock"/>.
        /// </summary>
        public static void Set(DateTimeOffset time)
        {
            NowProvider.Value = () => time;
        }

        /// <summary>
        /// Resets <see cref="Clock"/> to return the current <see cref="System.DateTimeOffset.Now"/>.
        /// </summary>
        public static void Reset()
        {
            NowProvider.Value = null;
        }
    }
}
