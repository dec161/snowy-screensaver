namespace SnowyScreensaver.Constants
{
    internal static class SnowfallParameters
    {
        public const int targetFramerate = 60;
        public const double updateIntervalMs = 1000 / targetFramerate;

        public const double minDistance = 0.2;
        public const double maxDistance = 7;

        public const int baseSpeed = 1200 / targetFramerate;
        public const int baseSize = 40;

        public const int snowflakeCount = 125;
    }
}
