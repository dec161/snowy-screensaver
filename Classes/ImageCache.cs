using System.Collections.Frozen;
using System.Drawing.Imaging;
using SnowyScreensaver.Constants;
using SnowyScreensaver.Properties;

namespace SnowyScreensaver.Classes
{
    internal class ImageCache
    {
        public CachedBitmap Village { get; }
        public FrozenDictionary<int, CachedBitmap> Snowflakes { get; }

        public ImageCache(Graphics graphics, Size villageSize)
        {
            Bitmap village = new(Resources.village, villageSize);
            Village = new(village, graphics);

            Dictionary<int, CachedBitmap> cachedSnowflakes = [];

            int minSize = (int)(SnowfallParameters.baseSize / SnowfallParameters.maxDistance);
            int maxSize = (int)(SnowfallParameters.baseSize / SnowfallParameters.minDistance);
            for (int size = minSize; size < maxSize; size++)
            {
                Bitmap snowflake = new(Resources.snowflake, new(size, size));
                cachedSnowflakes[size] = new(snowflake, graphics);
            }

            Snowflakes = cachedSnowflakes.ToFrozenDictionary();
        }
    }
}
