using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.Runtime.CompilerServices;
using System.Diagnostics;
namespace PhysarumCPU;

class Program
{
    static void Main()
    {
        string? projectDir = Path.GetDirectoryName(GetSourceFilePath()); 
        string loadPath = Path.Combine(projectDir ?? string.Empty, "sources.png");
        
        int color = 0;
        bool drawAgents = false;
        
        int worldWidth = 640;
        int worldHeight = 360;

        int agents = 0;
        
        int iterations = 1000;
        
        Random r = new Random();
        
        Physarum p = new Physarum(agents, worldWidth, worldHeight);
        
        p.AgentSpeed = new RangedDouble(r.NextDouble() * 4 + 4, r.NextDouble() * 2);
        Console.WriteLine($"Speed: {p.AgentSpeed.ToString()}");
        
        p.AgentTurnAngle = new RangedDouble(r.NextDouble() * Math.PI * 0.5, r.NextDouble() * Math.PI / 3);
        Console.WriteLine($"TurnAngle: {p.AgentTurnAngle.ToString()}");
        
        p.AgentDetectorLenght = new RangedDouble(r.NextDouble() * 4 + 4, r.NextDouble() * 2);
        Console.WriteLine($"DetectorLenght: {p.AgentDetectorLenght.ToString()}");
        
        p.AgentDetectorAngle = new RangedDouble(r.NextDouble() * Math.PI * 0.6, r.NextDouble() * Math.PI / 2);
        Console.WriteLine($"DetectorAngle: {p.AgentDetectorAngle.ToString()}");
        
        p.NecessaryTurn = new RangedDouble((r.NextDouble() - 0.5) * Math.PI / 4, Math.PI / 2);
        Console.WriteLine($"NecessaryTurn: {p.NecessaryTurn.ToString()}");
        
        p.CrazinessTime = new RangedDouble(15);
        
        p.CrazinessValue = new RangedDouble(r.NextDouble() * 4 + 1.5, r.NextDouble() * 4);
        Console.WriteLine($"Craziness: {p.CrazinessValue.ToString()}");
        
        int brightness = Math.Max((int)Math.Floor(1000/(p.CrazinessValue.Max() + 0.1)), 200);
        Console.WriteLine($"Brightness: {brightness}");
        
        p.Diffusion = 0.5;
        p.DiffusionSpeed = 7;
        p.Emission = 0.99;
        
        Image<Rgb24> gradients = Image.Load<Rgb24>(loadPath);
        Image<Rgb24> image = new Image<Rgb24>(worldWidth, worldHeight);
        
        string videoOutputPath = Path.Combine(projectDir ?? string.Empty, "output.mp4");
        var ffmpegStartInfo = new ProcessStartInfo
        {
            FileName = "ffmpeg",
            Arguments = $"-loglevel error -y -f rawvideo -pixel_format rgb24 -video_size {worldWidth}x{worldHeight} -framerate 30 -i - -c:v libx264 -pix_fmt yuv420p \"{videoOutputPath}\"",
            UseShellExecute = false,
            RedirectStandardInput = true,
            CreateNoWindow = true
        };
        using var ffmpegProcess = Process.Start(ffmpegStartInfo);
        using var ffmpegStream = ffmpegProcess?.StandardInput.BaseStream;
        byte[] pixelBuffer = new byte[worldWidth * worldHeight * 3];

        p.RebootAgents();
        
        for (int k = 0; k < iterations; k++)
        {
            for (int i = 0; i < worldWidth; i++)
            {
                for (int j = 0; j < worldHeight; j++)
                {
                    image[i,j] = gradients[Math.Max(999 - (int)Math.Round(p.Pheromone[i,j] * brightness), 0), color];
                }
            }

            if (drawAgents)
            {
                foreach (Agent agent in p.Agents)
                {
                    Point mod = new Point(worldWidth, worldHeight);
                    Point point = Funcs.Floor(agent.Position);
                    Point d1 = Funcs.Floor(Funcs.Mod(
                        agent.Position.Move(agent.Direction - agent.DetectorAngle, agent.DetectorLength), mod));
                    Point d2 = Funcs.Floor(Funcs.Mod(agent.Position.Move(agent.Direction, agent.DetectorLength), mod));
                    Point d3 = Funcs.Floor(Funcs.Mod(
                        agent.Position.Move(agent.Direction + agent.DetectorAngle, agent.DetectorLength), mod));
                    image[(int)point.X, (int)point.Y] = agent.Craziness == 0 ? Color.Red : Color.Blue;
                    image[(int)d1.X, (int)d1.Y] = Color.Green;
                    image[(int)d2.X, (int)d2.Y] = Color.Green;
                    image[(int)d3.X, (int)d3.Y] = Color.Green;
                }
            }

            image.CopyPixelDataTo(pixelBuffer);
            ffmpegStream?.Write(pixelBuffer);
            
            for(int i = 0; i < 5; i++)p.Step();
            
            Console.WriteLine($"{k} / {iterations}");
        }
        
        ffmpegStream?.Close();
        ffmpegProcess?.WaitForExit();
    }
    
    static string GetSourceFilePath([CallerFilePath] string? path = null) => path ?? string.Empty;
}
