using SnowyScreensaver.Classes;
using SnowyScreensaver.Constants;

namespace SnowyScreensaver.UserControls
{
    public partial class Snowfall : UserControl
    {
        private SnowflakeContainer Snowflakes { get; } = new();
        private System.Timers.Timer UpdateTimer { get; } = new(SnowfallParameters.updateIntervalMs);
        private ImageCache? ImageCache { get; set; }

        public Snowfall()
        {
            InitializeComponent();
            UpdateTimer.Elapsed += UpdateTimer_Elapsed;
        }

        private void UpdateTimer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            Snowflakes.Update();
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.DrawCachedBitmap(ImageCache!.Village, 0, 0);
            foreach (Snowflake snowflake in Snowflakes)
            {
                e.Graphics.DrawCachedBitmap(ImageCache.Snowflakes![snowflake.Size], snowflake.Left, snowflake.Top);
            }
        }

        private void Snowfall_Load(object sender, EventArgs e)
        {
            Graphics graphics = CreateGraphics();
            ImageCache = new(graphics, Size);

            Snowflakes.Create(Width, Height);
            UpdateTimer.Start();
        }
    }
}
