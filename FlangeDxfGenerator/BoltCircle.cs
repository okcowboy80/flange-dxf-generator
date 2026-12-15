using netDxf;

namespace FlangeDxfGenerator
{
    public static class BoltCircle
    {

        public static List<Vector2> GetHoleCenters(FlangeSpec spec)
        {
            int fullCircle = 360;
            double radius = spec.BoltCircleDiameter / 2;
            double holeSpacing = fullCircle / spec.HoleCount;

            List<Vector2> holeCenterVectors = new List<Vector2>();

            for(var i = 0; i < spec.HoleCount; i++)
            {
                double angle = (i + 0.5) * holeSpacing;
                double radians = (angle * Math.PI) / 180;
                double x = radius * Math.Cos(radians);
                double y = radius * Math.Sin(radians);
                holeCenterVectors.Add(new Vector2(x, y));
            }

            return holeCenterVectors;

        }
    }
}
