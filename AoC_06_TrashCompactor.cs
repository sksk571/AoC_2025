using System.Numerics;
using System.Text.RegularExpressions;
var data = File.ReadAllLines("input.txt");

//PartOne();
PartTwo();

void PartOne()
{
    var problems = new List<List<long>>();
    var answer = 0L;
    foreach (var line in data)
    {
        string[] parts = line.Split([" "], StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < parts.Length; ++i)
        {
            if (problems.Count <= i)
            {
                problems.Add(new List<long>());
            }
            switch (parts[i])
            {
                case "*":
                    answer += problems[i].Aggregate(1L, (a, b) => a * b);
                    break;
                case "+":
                    answer += problems[i].Sum();
                    break;
                default:
                    problems[i].Add(long.Parse(parts[i]));
                    break;
            }
        }
    }
    Console.WriteLine(answer);
}

void PartTwo()
{
    var problems = new List<List<BigInteger>>();
    BigInteger answer = 0L;
    int j = 0;
    foreach (var line in data)
    {
        string[] parts = line.Split([" "], StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < parts.Length; ++i)
        {
            if (problems.Count <= i)
            {
                problems.Add(new List<BigInteger>());
            }
            switch (parts[i])
            {
                case "*":
                    //Console.WriteLine(string.Join("*", problems[i]));
                    answer += problems[i].Aggregate((BigInteger)1L, (a, b) => a * b);
                    break;
                case "+":
                    //Console.WriteLine(string.Join("+", problems[i]));
                    answer += problems[i].Aggregate((BigInteger)0L, (a, b) => a + b);
                    break;
                default:
                    foreach (var (d, k) in parts[i].Select((c, k) => ((int)(c - '0'), k)))
                    {
                        if (problems[i].Count <= k)
                        {
                            problems[i].Add(new BigInteger());
                        }
                        else 
                        {
                            problems[i][k] *= 10;
                        }
                        problems[i][k] += d;
                    }
                    break;
            }
        }
        j++;
    }
    Console.WriteLine(answer);
}