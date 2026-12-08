// Part 1 -
// Given a seed string, generate a longer string using repeated seed characters
// and output the final password given the other input parameters.

using System;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;

public class Solution
{
  public static string Part1(string[] lines)
  {
    string seed = lines[0].Split(" ")[1];
    int startIdx = int.Parse(lines[1].Split(" ")[2]);
    int length = int.Parse(lines[2].Split(" ")[2]);

    string agg = seed;
    int curIdx = 0;
    int curLen = 1;
    while (agg.Length < startIdx + length)
    {
      string cur = agg.Substring(curIdx, curLen);
      string rev = "";
      foreach (char c in cur)
      {
        rev = c + rev;
      }
      agg += rev;
      curIdx++;
      curLen++;
    }

    return agg.Substring(startIdx - 1, length);
  }

  // public static int Part2(string[] lines) { return 0; }

  public static void Main(string[] args)
  {
    string fileName = "input.txt";
    if (args.Length == 1)
    {
      fileName = args[0] + ".txt";
    }
    string[] lines = System.IO.File.ReadAllLines(fileName);

    Stopwatch s = new Stopwatch();
    s.Start();
    string output = Part1(lines);
    s.Stop();
    System.Console.WriteLine("Part 1: " + output + " (" + s.Elapsed.Milliseconds + "ms)");

    //s.Restart();
    //output = Part2(lines);
    //s.Stop();
    //System.Console.WriteLine("Part 2: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}