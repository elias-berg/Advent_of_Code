// Part 1 -
// Given a massive list of instructions, find where the SHOVEL is at.

using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class Point
{
  public int X { get; set; }
  public int Y { get; set; }

  public Point() { }

  private int Parse(string val)
  {
    char sign = val[0];
    if (sign == '+' || sign == '-')
    {
      int dir = sign == '+' ? 1 : -1;
      return dir * int.Parse(val.Substring(1));
    }
    return int.Parse(val);
  }

  public Point(string toParse)
  {
    string[] parts = toParse.Split(",");
    X = Parse(parts[0]);
    Y = Parse(parts[1]);
  }

  public static Point Transform(Point source, Point transform)
  {
    return new Point() { X = source.X + transform.X, Y = source.Y + transform.Y };
  }

  public static Point Between(Point a, Point b)
  {
    return new Point() { X = (a.X + b.X) / 2, Y = (a.Y + b.Y) / 2 };
  }

  override
  public string ToString()
  {
    return $"{X},{Y}";
  }
}

public class Instruction
{
  public static string NO_DEPENDENCY = @"is at (\d+,\d+)";

  public static string DEPENDENCY_1 = @"is ([+-]\d+,[+-]\d+) from ([A-Z]+)";

  public static string DEPENDENCY_2 = @"is between ([A-Z]+) and ([A-Z]+)";

  public string ID { get; }

  public string? RelativeID { get; set; }
  public Point? RelativeLocation { get; set; }

  public List<string>? BetweenIDs { get; set; }

  public Point? Location { get; set; }

  public Instruction(string line)
  {
    int idx = line.IndexOf(" ");
    ID = line.Substring(0, idx);

    string remainder = line.Substring(idx + 1);
    var match = Regex.Match(remainder, NO_DEPENDENCY);
    if (match.Success)
    {
      Location = new Point(match.Groups[1].Value);
      return;
    }

    match = Regex.Match(remainder, DEPENDENCY_1);
    if (match.Success)
    {
      RelativeID = match.Groups[2].Value;
      RelativeLocation = new Point(match.Groups[1].Value);
      return;
    }

    match = Regex.Match(remainder, DEPENDENCY_2);
    if (match.Success)
    {
      BetweenIDs = new List<string>();
      BetweenIDs.Add(match.Groups[1].Value);
      BetweenIDs.Add(match.Groups[2].Value);
    }
  }


}

public class Solution
{
  private static Point Recurse(string curID, Dictionary<string, Instruction> instructions)
  {
    Instruction cur = instructions[curID];
    if (cur.RelativeID != null)
    {
      Point source = Recurse(cur.RelativeID, instructions);
      cur.Location = Point.Transform(source, cur.RelativeLocation);
      cur.RelativeID = null;
      cur.RelativeLocation = null;
    }
    else if (cur.BetweenIDs != null)
    {
      Point p1 = Recurse(cur.BetweenIDs[0], instructions);
      Point p2 = Recurse(cur.BetweenIDs[1], instructions);
      cur.Location = Point.Between(p1, p2);
      cur.BetweenIDs = null;
    }
    return cur.Location;
  }

  public static string Part1(string[] lines)
  {
    // We basically need to find the SHOVEL line and work back from there.
    // However, we should be conscious of the sheer number of instructions...
    // Since we have to iterate over all lines, we can be totally lazy about it.

    // These are going to be pairs of the ID and the unresolved instruction
    Dictionary<string, Instruction> instructions = new Dictionary<string, Instruction>();
    // These are resolved!
    Dictionary<string, Point> locations = new Dictionary<string, Point>();

    // Possible instructions include:
    // "is at" -> resolve it!
    // "is +/-x,+/-y from" -> cache it, it has a dependency
    // "is between" -> cache it since it has two dependencies. oof!

    foreach (string line in lines)
    {
      Instruction cur = new Instruction(line);
      instructions[cur.ID] = cur;
    }

    // Now, let's start from the shovel!
    Recurse("SHOVEL", instructions);

    return instructions["SHOVEL"].Location.ToString();
  }

  //public static int Part2(string[] lines) { return 0; }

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