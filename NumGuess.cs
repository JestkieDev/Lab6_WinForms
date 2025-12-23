using System;

public static class NumGuess
{
    public static double Calculate(double a, double b)
    {
        double part1 =
            Math.Sin(((Math.Pow(a, 3) + Math.Pow(b, 5)) / (Math.PI * 2)) * (Math.PI / 180));

        double part2 =
            Math.Pow(Math.Cos((a + b) * (Math.PI / 180)), 1.0 / 3.0);

        return part1 + part2;
    }
}
