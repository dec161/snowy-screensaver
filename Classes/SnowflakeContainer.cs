using System.Collections;
using SnowyScreensaver.Constants;

namespace SnowyScreensaver.Classes
{
    internal class SnowflakeContainer : IEnumerable<Snowflake>
    {
        private int Width { get; set; }
        private int Height { get; set; }
        private Random Random { get; } = new();
        private Snowflake[] Snowflakes { get; } = new Snowflake[SnowfallParameters.snowflakeCount];

        public void Update()
        {
            for (int i = 0; i < Snowflakes.Length; i++)
            {
                Snowflakes[i].Top += Snowflakes[i].Speed;
                if (Snowflakes[i].Top >= Height)
                {
                    RandomizeSnowflake(i, MoveSnowflakeToTop);
                }
            }
        }

        public void Create(int width, int height)
        {
            Width = width;
            Height = height;

            for (int i = 0; i < Snowflakes.Length; i++)
            {
                RandomizeSnowflake(i, MoveSnowflakeRandom);
            }
        }

        public IEnumerator<Snowflake> GetEnumerator()
        {
            return ((IEnumerable<Snowflake>)Snowflakes).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return Snowflakes.GetEnumerator();
        }
        
        private void RandomizeSnowflake(int index, Action<int> verticalPositionSetter)
        {
            double distance = (SnowfallParameters.maxDistance - SnowfallParameters.minDistance)
                * Random.NextDouble() + SnowfallParameters.minDistance;

            Snowflakes[index].Size = (int)(SnowfallParameters.baseSize / distance);
            Snowflakes[index].Speed = Math.Max((int)(SnowfallParameters.baseSpeed / distance), 1);

            Snowflakes[index].Left = Random.Next(Width - Snowflakes[index].Size);
            verticalPositionSetter(index);
        }

        private void MoveSnowflakeToTop(int index)
        {
            Snowflakes[index].Top = -Snowflakes[index].Size;
        }

        private void MoveSnowflakeRandom(int index)
        {
            Snowflakes[index].Top = Random.Next(Height - Snowflakes[index].Size);
        }
    }
}
