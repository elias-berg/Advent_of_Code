// Part 1 -
// Given a massive list of instructions, find where the SHOVEL is at.
//
// Part 2 -
// The instructions actually draw out a massive 'X'. Find the middle of it.

#nullable enable

using System;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class Slope
{
  // y = mx + b
  public double M;
  public double B;

  public string Key { get => $"y = {M}x + {B}"; }

  public Slope(Point a, Point b)
  {
    double y = b.Y - a.Y;
    double x = b.X - a.X;
    if (y == 0 || x == 0)
    {
      M = 0;
    }
    else
    {
      M = y / x;
    }
    B = b.Y - (M * b.X);
  }

  public static Point Intersection(Slope a, Slope b)
  {
    /*
      y = m1x + b1
      y = m2x + b2
      
      We have m and b, so we need to solve for each x and y.
      m1x + b1 = m2x + b2
      (m1x - m2x) = b2 - b1
      x = (b2 - b1)/(m1 - m2)

      Once we have x, we can just plug it in to get y.
    */
    double x = (b.B - a.B) / (a.M - b.M);
    return new Point()
    {
      X = (int)x,
      Y = (int)((a.M * x) + a.B)
    };
  }

  override
  public string ToString()
  {
    return this.Key;
  }
}

public class Point
{
  public double X { get; set; }
  public double Y { get; set; }

  public Point() { }

  private double Parse(string val)
  {
    char sign = val[0];
    if (sign == '+' || sign == '-')
    {
      int dir = sign == '+' ? 1 : -1;
      return dir * int.Parse(val.Substring(1));
    }
    return double.Parse(val);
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
  private static Point? Recurse(string curID, Dictionary<string, Instruction> instructions)
  {
    if (!instructions.ContainsKey(curID))
    {
      return null;
    }

    Instruction cur = instructions[curID];
    if (cur.RelativeID != null)
    {
      Point? source = Recurse(cur.RelativeID, instructions);
      if (source == null || cur.RelativeLocation == null)
      {
        return null;
      }
      cur.Location = Point.Transform(source, cur.RelativeLocation);
      cur.RelativeID = null;
      cur.RelativeLocation = null;
    }
    else if (cur.BetweenIDs != null)
    {
      Point? p1 = Recurse(cur.BetweenIDs[0], instructions);
      Point? p2 = Recurse(cur.BetweenIDs[1], instructions);
      if (p1 == null || p2 == null)
      {
        return null;
      }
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

    return instructions["SHOVEL"].Location!.ToString();
  }

  public static string Part2(string[] lines)
  {
    // Repeat part 1 and then get a bunch of plotted points
    Dictionary<string, Instruction> instructions = new Dictionary<string, Instruction>();
    Dictionary<string, bool> remaining = new Dictionary<string, bool>();
    foreach (string line in lines)
    {
      Instruction cur = new Instruction(line);
      instructions[cur.ID] = cur;
      if (cur.Location == null)
      {
        remaining[cur.ID] = true;
      }
    }

    // Now go through and find the slopes that appear the most
    bool foundChanges = false;
    Dictionary<string, Point> points = new Dictionary<string, Point>();
    Dictionary<string, int> slopes = new Dictionary<string, int>();
    do
    {
      foundChanges = false;
      List<string> keys = remaining.Keys.ToList();
      for (int i = 0; i < keys.Count; i++)
      {
        string id = keys[i];
        Instruction instruction = instructions[id];
        Point? foundLoc = Recurse(instruction.ID, instructions);
        if (foundLoc != null)
        {
          foundChanges = true;
          remaining.Remove(id);

          Point? loc = instruction.Location;
          if (loc != null && !points.ContainsKey(loc.ToString()))
          {
            foreach (Point p in points.Values)
            {
              Slope s = new Slope(loc, p);
              if (slopes.ContainsKey(s.ToString()))
              {
                slopes[s.ToString()] = slopes[s.ToString()] + 1;
              }
              else
              {
                slopes.Add(s.ToString(), 1);
              }
            }
            points.Add(loc.ToString(), loc);
          }
        }
      }
    } while (foundChanges);

    // Now for every 2 slopes, find where they intersect...

    // Now we have a bunch of slopes, so we can find the most common slopes
    List<KeyValuePair<string, int>> top5 = slopes.ToList().OrderByDescending((x) => x.Value).Take(20).ToList();
    foreach (KeyValuePair<string, int> slope in top5)
    {
      Console.WriteLine($"{slope.Key} = {slope.Value}");
    }

    return "";
  }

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

    s.Restart();
    output = Part2(lines);
    s.Stop();
    System.Console.WriteLine("Part 2: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}