// Part 1 -
// Count the three most common integer IDs in a list of IDs and return the multiplication of their value.
//
// Part 2 -
// Get the three least common integer IDs instead.

using System;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;

// Main method/class wrapper
public class Solution
{
  public static int Part(int which, string[] lines)
  {
    Dictionary<string, int> map = new Dictionary<string, int>();
    foreach (string line in lines)
    {
      map[line] = map.GetValueOrDefault(line, 0) + 1;
    }

    List<string> three;
    if (which == 1)
    {
      three = map.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).ToList();
    }
    else
    {
      three = map.OrderBy(x => x.Value).Take(3).Select(x => x.Key).ToList();
    }

    int multiplicand = 1;
    foreach (string id in three)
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
    int output = Part(1, lines);
    s.Stop();
    System.Console.WriteLine("Part 1: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
    s.Restart();
    output = Part(2, lines);
    s.Stop();
    System.Console.WriteLine("Part 2: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}