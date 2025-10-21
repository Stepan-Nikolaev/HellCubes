using Shared.Model;

namespace Libraries
{
    public class PoolShape
    {
        public ShapeEntity[] _shapeLibrary;

        public int CountShape => _shapeLibrary.Length;

        public ShapeEntity GetShape(int shapeID)
        {
            return _shapeLibrary[shapeID];
        }
    }
}
    