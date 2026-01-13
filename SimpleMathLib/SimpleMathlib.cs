using System.Numerics;

namespace SimpleMathLib;

public static class FactorialHelper
{
    public static long Factorial(int n)
    {
        if (n < 0)
        {
            throw new ArgumentException("Не может быть отрицательным");
        } else if (n > 20)
        {
            throw new OverflowException("Не может быть больше 20");
        }
        long result = 1;
        for (int i = 2; i <= n; i++)
        {
           result *= i; 
        }
        return result;   
    }
    
    public static BigInteger FactorialBig(int n)
    {
        if (n < 0)
        {
            throw new ArgumentException("Не может быть отрицательным");
        }
        
        BigInteger result = 1;
        for (int i = 2; i <= n; i++)
        {
            result *=  i; 
        }
        return result;   
    }
}

public static class SeriesCalculator
{
    public static long SumOfArithmeticProgression (int n, int a, int r)
    {
        if (n < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "Не может быть отрицательным");
        }
        
        long result = 0;
        long smej = a;
        for (int i = 0; i < n; i++)
        {
            result += smej;
            smej += r;
        }
        return result;
    }
    
    public static long SumOfGeometricProgression (int n, int a, int z)
    {
        if (n < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "Не может быть отрицательным");
        }

        if (z == 1)
        {
            return n*a;
        }
        
        long result = 0;
        long smej = a;
        for (int i = 0; i < n; i++)
        {
            result += smej;
            smej *= z;
        }
        return result;
    }

    public static double SumOfSeries(Func<int, double> termFormula, int n)
    {
        if (n < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "Не может быть отрицательным");
        }
        double result = 0;
        for (int i = 0; i < n; i++)
        {
            result += termFormula(i);
        }

        return result;
    }
}

