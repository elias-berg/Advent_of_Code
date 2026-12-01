// Part 1 -
// Count the three most common integer IDs in a list of IDs and return the multiplication of their value.

using System;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;

// Main method/class wrapper
public class Solution
{
  public static int Part1(string[] lines)
  {
    Dictionary<string, int> map = new Dictionary<string, int>();
    foreach (string line in lines)
    {
      map[line] = map.GetValueOrDefault(line, 0) + 1;
    }
    List<string> top3 = map.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).ToList();
    System.Console.WriteLine("Top 3 IDs: " + string.Join(", ", top3));
    int multiplicand = 1;
    foreach (string id in top3)
    {
      multiplicand *= int.Parse(id);
    }
    return multiplicand;
  }

  // Boiler plate runner code
  public static void Main(string[] args)
  {
    string fileName = "input.txt";
    if (args.Length == 1)
    {
      if (args[0] == "-sample")
      {
        fileName = "sample_input.txt";
      }
    }
    string[] lines = System.IO.File.ReadAllLines(fileName);


    Stopwatch s = new Stopwatch();
    s.Start();
    int output = Part1(lines);
    s.Stop();
    System.Console.WriteLine("Part 1: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}