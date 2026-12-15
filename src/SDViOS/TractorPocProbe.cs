using SDViOS.Diagnostics;

namespace SDViOS.Loader
{
    /// <summary>
    /// Minimal PoC: compiled into SDViOS, no SMAPI / no dynamic DLL / no Harmony.
    /// Proves GameHost can call an independent C# module from ExecuteDirectGameTick.
    /// </summary>
    public static class TractorPocProbe
    {
        private static bool _initialized;
        private static int _frameCount;
        private static int _lastLoggedFrame = -1;

        /// <summary>
        /// Call once when the direct tick pipeline first runs (process lifetime).
        /// Safe if called again: no-op.
        /// </summary>
        public static void Initialize()
        {
            if (_initialized) return;
            _initialized = true;
            try
            {
                EngineLogger.Log("[TractorPocProbe] Initialize OK (direct tick pipeline).");
            }
            catch
            {
                // Logger must never crash the host.
            }
        }

        /// <summary>
        /// Call once per CADisplayLink frame from ExecuteDirectGameTick.
        /// Keep work minimal: this runs on the main run loop at display rate.
        /// </summary>
        public static void OnTick()
        {
            if (!_initialized) return;

            _frameCount++;

            // Log first frame and then about every 5s at 60 Hz; never spam.
            if (_frameCount == 1 || (_frameCount - _lastLoggedFrame) >= 300)
            {
                _lastLoggedFrame = _frameCount;
                try
                {
                    EngineLogger.Log($"[TractorPocProbe] OnTick alive. caDisplayFrame={_frameCount}");
                }
                catch { }
            }
        }
    }
}
