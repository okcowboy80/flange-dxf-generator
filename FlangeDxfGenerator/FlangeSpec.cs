
using System.Xml.Linq;

namespace FlangeDxfGenerator
{
    public class FlangeSpec
    {
        public double OutsideDiameter { get; set; }
        public double BoltCircleDiameter { get; set; }
        public int HoleCount { get; set; }
        public double HoleDiameter { get; set; }
        public double Thickness { get; set; }
        public double? BoreDiameter { get; set; }

        public override string ToString()
        {
            string result = $"Outside diameter: {OutsideDiameter:F3} in\n";
            result += $"Bolt circle diameter: {BoltCircleDiameter:F3} in\n";
            result += $"Hole diameter: {HoleDiameter:F3} in\n";
            result += $"Hole count: {HoleCount}\n";
            result += $"Thickness: {Thickness:F3} in\n";

            result += BoreDiameter.HasValue ? $"Bore diameter: {BoreDiameter:F3} in" : "Bore diameter: none";

            return result;
        }

    }
}
