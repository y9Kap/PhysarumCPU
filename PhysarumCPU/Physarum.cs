namespace PhysarumCPU;

public class Physarum
{
    public Physarum(int agentsCount, int width, int height)
    {
        Random r = new Random();
        Agents = new List<Agent>();
        for (int i = 0; i < agentsCount; i++)
        {
            Agent agent = new Agent(new Point(r.NextDouble() * width, r.NextDouble() * height), r.NextDouble() * Math.PI * 2);
            Agents.Add(agent);
        }
        Pheromone = new double[width, height];
    }
    public Physarum(int agentsCount, double[,] pheromone)
    {
        Random r = new Random();
        Agents = new List<Agent>();
        int width = pheromone.GetLength(1);
        int height = pheromone.GetLength(0);
        for (int i = 0; i < agentsCount; i++)
        {
            Agent agent = new Agent(new Point(r.NextDouble() * width, r.NextDouble() * height), r.NextDouble() * Math.PI * 2);
            Agents.Add(agent);
        }
        Pheromone = pheromone;
    }
    
    public RangedDouble AgentSpeed {get; set;}
    public RangedDouble AgentTurnAngle {get; set;}
    
    public RangedDouble NecessaryTurn {get; set;}
    
    public RangedDouble AgentDetectorLenght {get; set;}
    public RangedDouble AgentDetectorAngle {get; set;}
    
    public RangedDouble CrazinessTime {get; set;}
    public RangedDouble CrazinessValue {get; set;}
    
    public double Diffusion {get; set;}

    public int DiffusionSpeed { get; set; }
    
    public double Emission {get; set;}
    
    public List<Agent> Agents { get; set; }
    public double[,] Pheromone { get; set; }

    public void RebootAgents()
    {
        foreach (Agent agent in Agents)
        {
            agent.Speed = AgentSpeed.GetValue();
            agent.TurnAngle = AgentTurnAngle.GetValue();
            agent.DetectorLength = AgentDetectorLenght.GetValue();
            agent.DetectorAngle = AgentDetectorAngle.GetValue();
            agent.CrazinessTime = (int)Math.Round(CrazinessTime.GetValue());
            agent.CrazinessValue = CrazinessValue.GetValue();
        }
    }
    
    public void Step()
    {
        double[,] nextPheromone = Pheromone;
        foreach (var agent in Agents)
        {
            Point pos = Funcs.Floor(agent.Position);
            nextPheromone[(int)pos.X, (int)pos.Y]++;
            agent.NextStep(Pheromone, NecessaryTurn);
        }
        Pheromone = nextPheromone;
        for(int i = 0; i < DiffusionSpeed; i++) DiffusePheromone();
    }

    void DiffusePheromone()
    {
        int width = Pheromone.GetLength(0);
        int height = Pheromone.GetLength(1);
        double[,] result = new double[width, height];
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                result[i, j] = Pheromone[i, j] * (1 - Diffusion);
                
                result[i, j] += Pheromone[Funcs.Mod(i + 1, width), j] / 4 * Diffusion;
                result[i, j] += Pheromone[Funcs.Mod(i - 1, width), j] / 4 * Diffusion;
                result[i, j] += Pheromone[i, Funcs.Mod(j + 1, height)] / 4 * Diffusion;
                result[i, j] += Pheromone[i, Funcs.Mod(j - 1, height)] / 4 * Diffusion;

                result[i, j] *= Emission;
            }
        }
        Pheromone = result;
    }
}

public struct RangedDouble
{
    public RangedDouble(double value, double range = 0)
    {
        MediumValue = value;
        Range = range;
    }
    public double MediumValue {get; set;}
    public double Range {get; set;}

    public double GetValue()
    {
        Random random = new Random();
        return MediumValue + Range * (random.NextDouble() - 0.5);
    }

    public double Max()
    {
        return MediumValue + Range / 2;
    }
    public double Min()
    {
        return MediumValue - Range / 2;
    }
    public string ToString()
    {
        return $"{MediumValue} +- {Range / 2}";
    }
}