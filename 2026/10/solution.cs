using System;
using System.Diagnostics;
using System.Collections.Generic;

public class Entry
{
  public int X { get; set; }
  public int Y { get; set; }

  public string Key { get; set; }
  public int Depth { get; set; }

  public Entry(int x, int y, int depth)
  {
    X = x;
    Y = y;
    Key = $"{X},{Y}";
    Depth = depth;
  }

  public Entry(string key, int depth)
  {
    Key = key;
    string[] parts = key.Split(",");
    X = int.Parse(parts[0]);
    Y = int.Parse(parts[1]);
    Depth = Depth;
  }
}

public class Solution
{
  private static int SolveRobot(int x, int y, List<string> region)
  {
    // BFS!
    Queue<Entry> q = new Queue<Entry>();
    Dictionary<string, bool> visited = new Dictionary<string, bool>();
    q.Enqueue(new Entry(x, y, 0));

    while (q.Count > 0)
    {
      Entry cur = q.Dequeue();
      visited[cur.Key] = true;

      // We're guaranteed these should be safe!
      int[][] neighbors =
      {
        new int[] { cur.X, cur.Y + 1 },
        new int[] { cur.X, cur.Y - 1 },
        new int[] { cur.X + 1, cur.Y },
        new int[] { cur.X - 1, cur.Y }
      };

      foreach (int[] n in neighbors)
      {
        char val = region[n[1]][n[0]];
        if (val != '#')
        {
          // We found the safehouse at a neighboring node!
          if (val == 'S')
          {
            return cur.Depth + 1;
          }
          // Enqueue the neighbor
          if (!visited.ContainsKey($"{n[0]},{n[1]}"))
          {
            q.Enqueue(new Entry(n[0], n[1], cur.Depth + 1));
          }
        }
      }
    }
    return 1;
  }

  private static long ProcessRegion(List<string> region)
  {
    long regionTotal = 0;

    // The second line is ALWAYS where the robots ('@') are.
    string robotLine = region[1];
    int idx = robotLine.IndexOf('@');
    while (idx != -1)
    {
      regionTotal += SolveRobot(idx, 1, region);

      idx = robotLine.IndexOf('@', idx + 1);
    }
    return regionTotal;
  }

  public static long Part1(string[] lines)
  {
    // For each set of lines, we'll look for the "start" ##### line and then the final line,
    // skipping all newlines, and then solve for each robot in that grid.
    // Once done, we'll move onto the next grid!
    long total = 1;
    List<string> region = new List<string>();
    foreach (string line in lines)
    {
      string trimmed = line.Trim();
      if (trimmed.Length == 0)
      {
        // Solve the current region
        total *= ProcessRegion(region);
        region = new List<string>(); // Reset
      }
      else
      {
        region.Add(trimmed);
      }
    }
    // Process the final region!
    return total * ProcessRegion(region);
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
    long output = Part1(lines);
    s.Stop();
    System.Console.WriteLine("Part 1: " + output + " (" + s.Elapsed.Milliseconds + "ms)");

    //s.Restart();
    //output = Part2(lines);
    //s.Stop();
    //System.Console.WriteLine("Part 2: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}