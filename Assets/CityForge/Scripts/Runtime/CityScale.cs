using UnityEngine;
namespace CityForge.V5
{
    public static class CityScale
    {
        public const float MetresPerUnityUnit = 1;
        public const float CityTileMetres = 16;
        public const float LotGridMetres = 4;
        public const int SmallDistrictMetres = 1024;
        public const int MediumDistrictMetres = 2048;
        public const int LargeDistrictMetres = 4096;
        public static readonly Rect TestDistrictBounds = new Rect(-512, -160, 1024, 1024);
        public static readonly float[] ZoomHalfHeights = { 1200, 600, 300, 150, 75, 37.5f };
    }
}
