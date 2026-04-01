using System;
using System.Drawing;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مقياس DPI الفعلي للشاشة (بعد تفعيل وضع DPI في app.manifest) لتكبير الأبعاد الثابتة بالبكسل.
    /// </summary>
    public static class DpiHelper
    {
        private static bool _initialized;
        private static float _scaleX = 1f;
        private static float _scaleY = 1f;

        /// <summary>يُستدعى مرة في بداية Main قبل أي نافذة.</summary>
        public static void EnsureInitialized()
        {
            if (_initialized) return;
            _initialized = true;
            try
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                {
                    _scaleX = g.DpiX / 96f;
                    _scaleY = g.DpiY / 96f;
                    if (_scaleX < 0.5f || _scaleX > 4f) _scaleX = 1f;
                    if (_scaleY < 0.5f || _scaleY > 4f) _scaleY = 1f;
                }
            }
            catch
            {
                _scaleX = _scaleY = 1f;
            }
        }

        public static float ScaleFactorX
        {
            get { EnsureInitialized(); return _scaleX; }
        }

        public static float ScaleFactorY
        {
            get { EnsureInitialized(); return _scaleY; }
        }

        public static int ScaleX(int designPixels96)
        {
            EnsureInitialized();
            return Math.Max(1, (int)Math.Round(designPixels96 * _scaleX));
        }

        public static int ScaleY(int designPixels96)
        {
            EnsureInitialized();
            return Math.Max(1, (int)Math.Round(designPixels96 * _scaleY));
        }
    }
}
