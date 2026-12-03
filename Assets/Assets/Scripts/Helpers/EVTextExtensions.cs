using UnityEngine;

namespace Assets.Scripts.Helpers
{
    public static class EVTextExtensions
    {
        public static string ToEVString(this int value) =>
            ((float)value).ToEVString();
        
        public static string ToEVString(this float value)
        {
            int magnitude = 0;
            while (Mathf.Abs(value) >= 1_000)
            {
                value /= 1000;
                magnitude++;
            }

            string magnitudeSuffix = magnitude.MagnitudeLetter();
            return $"{value.DecimalFormat()}{magnitudeSuffix}";
        }

        private static string MagnitudeLetter(this int magnitude) =>
            magnitude switch
            {
                1 => "K",
                2 => "M",
                3 => "B",
                4 => "T",
                _ => ""
            };

        private static string DecimalFormat(this float value) =>
            Mathf.Abs(value) < 10
                ? value.ToString("F1")
                : value.ToString("N0");
    }
}