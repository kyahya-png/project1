using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<double> numbers = new List<double> { 10, 12, 11, 15, 13, 14, 12, 100, 11, 12 };
        numbers.Sort();

        double q1 = GetMedian(numbers.Take(numbers.Count / 2).ToList());
        double q3 = GetMedian(numbers.Skip((numbers.Count + 1) / 2).ToList());
        double iqr = q3 - q1;

        double lowerBound = q1 - (1.5 * iqr);
        double upperBound = q3 + (1.5 * iqr);

        foreach (var num in numbers)
        {
            string status = (num < lowerBound || num > upperBound) ? "Outlier" : "Normal";
            Console.WriteLine($"Number: {num} -> {status}");
        }
    }

    static double GetMedian(List<double> list)
    {
        int count = list.Count;
        if (count % 2 == 0)
            return (list[count / 2 - 1] + list[count / 2]) / 2.0;
        return list[count / 2];
    }
}
