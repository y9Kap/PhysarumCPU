namespace PhysarumCPU;

public static class Funcs
{
    public static Point Floor(Point p)
    {
        return new Point(Math.Floor(p.X), Math.Floor(p.Y));
    }
    public static int Mod(int num, int mod)
    {
        if (num < 0) return num % mod + mod;
        else return num % mod;
    }
    public static double Mod(double num, double mod)
    {
        if (num < 0) return num % mod + mod;
        else return num % mod;
    }
    public static Point Mod(Point point, Point mod)
    {
        return new Point(Mod(point.X, mod.X), Mod(point.Y, mod.Y));
    }

    public static Point Move(this Point point, double angle, double length)
    {
        return point + new Point(angle) * length;
    }
}