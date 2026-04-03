namespace PhysarumCPU;

public class Agent
{
    public Agent(Point position, double direction = 0)
    {
        Position =  position;
        Direction = direction;
    }
    public double TurnAngle { get; set; }
    public double Speed { get; set; }
    
    public Point Position{ get; set;}
    public double Direction { get; set; }
    
    public double DetectorAngle { get; set; }
    public double DetectorLength { get; set; } 
    
    public double CrazinessValue { get; set; }
    public int CrazinessTime { get; set; }
    public int Craziness { get; set; }

    public void NextStep(double[,] pheromone, RangedDouble necessaryTurn)
    {
        Point mod = new Point(pheromone.GetLength(0), pheromone.GetLength(1));
        Point left = Funcs.Floor(Funcs.Mod(Position.Move(Direction - DetectorAngle, DetectorLength), mod));
        Point mid = Funcs.Floor(Funcs.Mod(Position.Move(Direction, DetectorLength), mod));
        Point right = Funcs.Floor(Funcs.Mod(Position.Move(Direction + DetectorAngle, DetectorLength), mod));
        
        double[] cases = {pheromone[(int)mid.X, (int)mid.Y], pheromone[(int)right.X, (int)right.Y], pheromone[(int)left.X, (int)left.Y]};
        double max = cases.Max();
        if (max > CrazinessValue) Craziness = CrazinessTime;
        int i;
        if(Craziness == 0) i = cases.IndexOf(max);
        else
        {
            i = cases.IndexOf(cases.Min());
            Craziness--;
        }
        Direction += TurnAngle * (Funcs.Mod(i+1, 3) - 1);
        Position = Funcs.Mod(Position.Move(Direction + necessaryTurn.GetValue(), Speed), mod);
    }
}

public struct Point
{
    public Point(double x, double y)
    {
        X = x;
        Y = y;
    }
    
    public Point(double dir)
    {
        X = Math.Cos(dir);
        Y = Math.Sin(dir);
    }

    public string ToString()
    {
        return $"({X}; {Y})";
    }
    
    public double X { get; set; }
    public double Y { get; set; }

    public static Point operator +(Point p1, Point p2)
    {
        return new Point(p1.X + p2.X, p1.Y + p2.Y);
    }
    public static Point operator -(Point p1, Point p2)
    {
        return new Point(p1.X - p2.X, p1.Y - p2.Y);
    }
    public static Point operator *(Point p1, Point p2)
    {
        return new Point(p1.X * p2.X, p1.Y * p2.Y);
    }
    public static Point operator *(Point p1, double d)
    {
        return new Point(p1.X * d, p1.Y * d);
    }
    public static Point operator /(Point p1, Point p2)
    {
        return new Point(p1.X / p2.X, p1.Y / p2.Y);
    }
    public static Point operator /(Point p1, double d)
    {
        return new Point(p1.X / d, p1.Y / d);
    }
}