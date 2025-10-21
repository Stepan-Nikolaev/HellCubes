using Shared.Model;

namespace Libraries
{
    public class PoolColor
    {
        public ColorEntity[] _colorsLibrary;

        public int CountColor => _colorsLibrary.Length;

        public ColorEntity GetColor(int colorID)
        {
            return _colorsLibrary[colorID];
        }
    }
}
