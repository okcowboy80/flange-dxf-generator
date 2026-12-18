
namespace FlangeDxfGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FlangeSpec flangeSpec = new();
            flangeSpec.OutsideDiameter = 9.0;
            flangeSpec.BoltCircleDiameter = 7.5;
            flangeSpec.HoleCount = 8;
            flangeSpec.HoleDiameter = 0.75;
            flangeSpec.Thickness = 0.94;
            flangeSpec.BoreDiameter = 4.57;

            Console.WriteLine(flangeSpec);
            List<string> errorMessages = FlangeValidator.Validate(flangeSpec);

            if (errorMessages.Count > 0)
            {
                Console.WriteLine("Cannot generate drawing. Fix these problems:");
                foreach(string message in errorMessages)
                {
                    Console.WriteLine($"- {message}");
                }
                Environment.ExitCode = 1;
                return;
            }
            bool saved = FlangeDrawing.Create(flangeSpec, "flange.dxf");
            Console.WriteLine("Saved: " + saved);
            Console.WriteLine(Path.GetFullPath("flange.dxf"));

        }
    }
}
