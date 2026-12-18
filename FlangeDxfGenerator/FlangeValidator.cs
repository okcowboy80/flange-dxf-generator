
namespace FlangeDxfGenerator
{
    public static class FlangeValidator
    {
        private const int MinHoleCount = 3;
        private const double MinWebThickness = 0.125;

        public static List<string> Validate(FlangeSpec spec)
        {
            List<string> errorMessages = new List<string>();

            if (spec.OutsideDiameter <= 0)
            {
                errorMessages.Add($"Outside diameter must be greater than 0 (got {spec.OutsideDiameter:F3}).");
            }
            if (spec.BoltCircleDiameter <= 0)
            {
                errorMessages.Add($"Bolt circle diameter must be greater than 0 (got {spec.BoltCircleDiameter:F3}).");
            }
            if (spec.HoleDiameter <= 0)
            {
                errorMessages.Add($"Hole diameter must be greater than 0 (got {spec.HoleDiameter:F3}).");
            }
            if (spec.Thickness <= 0)
            {
                errorMessages.Add($"Thickness must be greater than 0 (got {spec.Thickness:F3}).");
            }
            if (spec.HoleCount < MinHoleCount)
            {
                errorMessages.Add($"Hole count must be at least {MinHoleCount} (got {spec.HoleCount}).");
            }
            if (spec.BoreDiameter.HasValue && spec.BoreDiameter.Value <= 0)
            {
                errorMessages.Add($"Bore diameter must be greater than 0 when given (got {spec.BoreDiameter.Value:F3}).");
            }

            if (errorMessages.Count > 0)
            {
                return errorMessages;
            }

            double flangeRadius = spec.OutsideDiameter / 2;
            double boltCircleRadius = spec.BoltCircleDiameter / 2;
            double holeRadius = spec.HoleDiameter / 2;
            double boreRadius = 0;
            if (spec.BoreDiameter.HasValue)
            {
                boreRadius = spec.BoreDiameter.Value / 2;
            }

            double edgeWeb = flangeRadius - boltCircleRadius - holeRadius;
            double boreWeb = boltCircleRadius - holeRadius - boreRadius;
            double chord = spec.BoltCircleDiameter * Math.Sin(Math.PI / spec.HoleCount);
            double holeToHoleWeb = chord - spec.HoleDiameter;

            if (spec.BoltCircleDiameter >= spec.OutsideDiameter)
            {
                errorMessages.Add($"Bolt circle diameter ({spec.BoltCircleDiameter:F3}) must be smaller than the outside diameter ({spec.OutsideDiameter:F3}).");
            }

            if (edgeWeb < MinWebThickness)
            {
                errorMessages.Add($"Holes are too close to the outer edge: {edgeWeb:F3} in of material left (minimum {MinWebThickness:F3}).");
            }

            if (spec.BoreDiameter.HasValue && boreWeb < MinWebThickness)
            {
                errorMessages.Add($"Holes are too close to the bore: {boreWeb:F3} in of material left (minimum {MinWebThickness:F3}).");
            }

            if (holeToHoleWeb < MinWebThickness)
            {
                errorMessages.Add($"Holes are too close to each other: {holeToHoleWeb:F3} in of material left (minimum {MinWebThickness:F3}).");
            }

            return errorMessages;
        }
    }
}
