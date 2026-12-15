// FlangeDrawing.cs
// Summary: Builds a 2D DXF drawing of a flange from a FlangeSpec.
// The flange is centered at (0, 0). The method draws the outer edge,
// an optional center bore, and the bolt holes (positions come from
// BoltCircle.GetHoleCenters), then saves the drawing to a DXF file.
// All sizes in FlangeSpec are diameters; netDxf circles need radii,
// so every diameter is divided by 2 before drawing.

using netDxf;            // DxfDocument (the drawing) and Vector2 (an X/Y point)
using netDxf.Entities;   // Circle (a drawable circle entity)

namespace FlangeDxfGenerator
{
    // Static "toolbox" class: no objects are created; call FlangeDrawing.Create(...) directly.
    public static class FlangeDrawing
    {
        // Draws the flange described by 'spec' and saves it to 'filePath'.
        // Returns true if netDxf reports the file saved successfully.
        public static bool Create(FlangeSpec spec, string filePath)
        {
            // Start with an empty drawing.
            DxfDocument doc = new DxfDocument();

            // Outer edge: a circle at the flange center, sized from the outside diameter.
            Vector2 center = new Vector2(0, 0);
            double outerRadius = spec.OutsideDiameter / 2;
            Circle outerCircle = new Circle(center, outerRadius);
            doc.Entities.Add(outerCircle);

            // Center bore: only drawn when a bore diameter was given (BoreDiameter is a nullable double).
            if (spec.BoreDiameter.HasValue)
            {
                double boreRadius = spec.BoreDiameter.Value / 2;
                Circle boreCircle = new Circle(center, boreRadius);
                doc.Entities.Add(boreCircle);
            }

            // Bolt holes: get each hole's center point from the bolt-circle math,
            // then draw one circle per hole. All holes share the same radius,
            // so it is calculated once, before the loop.
            List<Vector2> holeCenters = BoltCircle.GetHoleCenters(spec);
            double holeRadius = spec.HoleDiameter / 2;

            foreach (Vector2 holeCenter in holeCenters)
            {
                Circle holeCircle = new Circle(holeCenter, holeRadius);
                doc.Entities.Add(holeCircle);
            }

            // Write the drawing to disk and pass back whether it worked.
            return doc.Save(filePath);
        }
    }
}