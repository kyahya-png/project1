using System;
using System.Linq;

class StatisticsProgram
{
    public class StatResults
    {
        public double Mean { get; set; }
        public double Mode { get; set; }
        public double Median { get; set; }
        public double Variance { get; set; }
        public double P20 { get; set; }
        public double Q3 { get; set; }
        public double Range { get; set; }
        public double IQR { get; set; }
        public double StdDeviation { get; set; }
        public double SumDeviations { get; set; }
    }

    static void Main()
    {
        double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

        StatResults results = CalculateStatistics(data);

        Console.WriteLine("--- Statistics Results ---");
        Console.WriteLine($"(i) Mean: {results.Mean:F2}");
        Console.WriteLine($"(ii) Mode: {results.Mode}");
        Console.WriteLine($"(iii) Median: {results.Median}");
        Console.WriteLine($"(iv) Variance: {results.Variance:F2}");
        Console.WriteLine($"(v) P20: {results.P20}");
        Console.WriteLine($"(vi/viii) P50/Q2: {results.Median}");
        Console.WriteLine($"(vii/ix) Q3: {results.Q3}");
        Console.WriteLine($"(x) Range: {results.Range}");
        Console.WriteLine($"(xi) IQR: {results.IQR}");
        Console.WriteLine($"(xii) Std Deviation: {results.StdDeviation:F2}");
        Console.WriteLine($"(xiii) Sum of Deviations: {results.SumDeviations:F2}");

        Console.ReadLine();
    }

    static StatResults CalculateStatistics(double[] inputData)
    {
        double[] data = (double[])inputData.Clone();
        int n = data.Length;
        Array.Sort(data);

        double mean = data.Average();

        double mode = data.GroupBy(v => v)
                          .OrderByDescending(g => g.Count())
                          .First()
                          .Key;

        double median = (n % 2 == 0)
            ? (data[n / 2 - 1] + data[n / 2]) / 2
            : data[n / 2];

        double variance = data.Select(d => Math.Pow(d - mean, 2)).Sum() / n;

        double q1 = data[(int)(0.25 * n)];
        double q3 = data[(int)(0.75 * n)];

        return new StatResults
        {
            Mean = mean,
            Mode = mode,
            Median = median,
            Variance = variance,
            StdDeviation = Math.Sqrt(variance),
            P20 = data[(int)(0.20 * n)],
            Q3 = q3,
            Range = data[n - 1] - data[0],
            IQR = q3 - q1,
            SumDeviations = data.Select(d => d - mean).Sum()
        };
    }
}
