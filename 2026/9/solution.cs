// Part 1 -
// Given a 2D array of "traces", figure out which traces are guaranteed to be
// placed and then return an expected print time based on trace type and position.

#nullable enable

using System;
using System.Diagnostics;
using System.Collections.Generic;

public class Node
{
  private enum Direction
  {
    UP = 0,
    RIGHT = 1,
    DOWN = 2,
    LEFT = 3
  }

  private static Dictionary<int, char> TRACE_MAP = new Dictionary<int, char>()
  {
    { 0b0011, 'L' },
    { 0b0101, '|' },
    { 0b1001, 'J' },
    { 0b0110, 'F' },
    { 0b1010, '-' },
    { 0b1100, '7' }
  };

  private static Dictionary<int, char> BLOCK_MAP = new Dictionary<int, char>()
  {
    { 0b0011, '7' },
    { 0b0101, '-' },
    { 0b1001, 'F' },
    { 0b0110, 'J' },
    { 0b1010, '|' },
    { 0b1100, 'L' }
  };

  public char Value { get; set; }

  public bool?[] Neighbors { get; set; }

  private void ForceSetNeighbors()
  {
    if (Value == '#')
    {
      Neighbors = new bool?[] { false, false, false, false };
    }
    else if (Value == '-') // Right + Left
    {
      Neighbors = new bool?[] { false, true, false, true };
    }
    else if (Value == '|') // Up + Down
    {
      Neighbors = new bool?[] { true, false, true, false };
    }
    else if (Value == 'F') // Right + Down
    {
      Neighbors = new bool?[] { false, true, true, false };
    }
    else if (Value == 'L') // Up + Right
    {
      Neighbors = new bool?[] { true, true, false, false };
    }
    else if (Value == '7') // Left + Down
    {
      Neighbors = new bool?[] { false, false, true, true };
    }
    else if (Value == 'J') // Up + Left
    {
      Neighbors = new bool?[] { true, false, false, true };
    }
  }

  public Node(char c)
  {
    Value = c;
    Neighbors = new bool?[] { null, null, null, null };
    ForceSetNeighbors();
  }

  private void ResolveValue()
  {
    int blocks = 0;
    int traces = 0;
    for (int d = 0; d < 4; d++)
    {
      bool? cur = Neighbors[d];
      if (cur == false)
      {
        blocks += (int)Math.Pow(2, d);
      }
      else if (cur == true)
      {
        traces += (int)Math.Pow(2, d);
      }
    }

    if (TRACE_MAP.ContainsKey(traces))
    {
      Value = TRACE_MAP[traces];
    }
    else if (BLOCK_MAP.ContainsKey(blocks))
    {
      Value = BLOCK_MAP[blocks];
    }
    ForceSetNeighbors();
  }

  // 0 = up, 1 = right, 2 = down, 3 = left
  public void AddNeighbor(int dir, Node n)
  {
    // The value ends up being the OPPOSITE of the neighbor.
    // E.g. if we're looking at the left neighbor, we check if the neighbor
    // has a trace that allows right.
    if (Value != '.' || n.Value == '.')
    {
      return;
    }

    Neighbors[dir] = n.Neighbors[(dir + 2) % 4];
    ResolveValue();
  }
}

public class Solution
{
  private static long CalculatePrintTime(List<List<Node>> grid)
  {
    Dictionary<char, int> tracePrintTime = new Dictionary<char, int>
    {
      { '#', 0 },
      { '.', 0 },
      { '|', 2 },
      { '-', 3 },
      { 'F', 5 },
      { '7', 7 },
      { 'L', 11 },
      { 'J', 13 }
    };

    long total = 0;
    for (int r = 0; r < grid.Count; r++)
    {
      for (int c = 0; c < grid[r].Count; c++)
      {
        int factor = 1 + (r * 1) + (c * 1000);
        total += tracePrintTime[grid[r][c].Value] * factor;
      }
    }
    return total;
  }

  private static Node Blocker = new Node('#');

  private static Node GetNeighbor(List<List<Node>> grid, int r, int c)
  {
    if (r >= 0 && r < grid.Count && c >= 0 && c < grid[r].Count)
    {
      return grid[r][c];
    }
    return Blocker;
  }

  private static bool TryReplacements(List<List<Node>> grid)
  {
    bool madeReplacement = false;
    for (int r = 0; r < grid.Count; r++)
    {
      for (int c = 0; c < grid[r].Count; c++)
      {
        Node cur = grid[r][c];
        if (cur.Value == '.')
        {
          Node[] neighbors =
          {
            GetNeighbor(grid, r - 1, c),
            GetNeighbor(grid, r, c + 1),
            GetNeighbor(grid, r + 1, c),
            GetNeighbor(grid, r, c - 1)
          };
          for (int dir = 0; dir < 4; dir++)
          {
            grid[r][c].AddNeighbor(dir, neighbors[dir]);
          }
          if (cur.Value != '.')
          {
            madeReplacement = true;
          }
        }
      }
    }
    return madeReplacement;
  }

  public static long Part1(string[] lines)
  {
    // First, make a grid of Nodes
    List<List<Node>> grid = new List<List<Node>>();
    for (int r = 0; r < lines.Length; r++)
    {
      grid.Add(new List<Node>());
      for (int c = 0; c < lines[r].Length; c++)
      {
        char val = lines[r][c];
        // Replace the corners on the fly!
        if (val == '.')
        {
          if (r == 0)
          {
            if (c == 0)
            {
              val = 'F';
            }
            else if (c == lines[r].Length - 1)
            {
              val = '7';
            }
          }
          else if (r == lines.Length - 1)
          {
            if (c == 0)
            {
              val = 'L';
            }
            else if (c == lines[r].Length - 1)
            {
              val = 'J';
            }
          }
        }
        grid[r].Add(new Node(val));
      }
    }

    // In a loop, try to keep making replacements
    while (TryReplacements(grid))
    {
      // Debug print the grid
      /*
        for (int r = 0; r < grid.Count; r++)
        {
          for (int c = 0; c < grid[r].Count; c++)
          {
            System.Console.Write(grid[r][c].Value);
          }
          System.Console.WriteLine();
        }
        System.Console.WriteLine();
      */
    }

    return CalculatePrintTime(grid);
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