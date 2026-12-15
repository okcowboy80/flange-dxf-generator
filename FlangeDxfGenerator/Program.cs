using netDxf;

namespace FlangeDxfGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            FlangeSpec flangeSpec = new();
            flangeSpec.OutsideDiameter = 9.0;
            flangeSpec.BoltCircleDiameter = 7.5;
            flangeSpec.HoleCount = 8;
            flangeSpec.HoleDiameter = 0.75;
            flangeSpec.Thickness = 0.94;
            flangeSpec.BoreDiameter = 4.57;

            Console.WriteLine(flangeSpec);

            List<Vector2> holeCenterVectors = BoltCircle.GetHoleCenters(flangeSpec);

            foreach (var vector2 in holeCenterVectors)
            {
                Console.WriteLine($"({vector2.X:F3}, {vector2.Y:F3})");
            }

            Console.WriteLine("Saved: " + FlangeDrawing.Create(flangeSpec, "flange.dxf"));
            Console.WriteLine(Path.GetFullPath("flange.dxf"));
        }
    }
}
