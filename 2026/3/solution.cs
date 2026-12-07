// Part 1 -
// You're given a 2D array of tree locations (# == tree, . == empty).
// Find out how many squares of trees there are where a square is just one tree at each of 4 corners.
//
// Part 2 -
// Same as part 1, but now the squares can rotate. I.e. the top-right corner may not be 3 steps away, directly, but 
// instead, 2 right + 1 down or 1 right + 2 down, etc. The transform applies clockwise.

using System;
using System.Diagnostics;
using System.Collections.Generic;

// Main method/class wrapper
public class Solution
{
  private static char NextPosition(string[] grid, int x, int y, int w, int h)
  {
    int nx = x + w;
    int ny = y + h;
    if (nx >= 0 && nx < grid[0].Length && ny >= 0 && ny < grid.Length)
    {
      return grid[ny][nx];
    }
    return '.';
  }

  public static int Part(int which, string[] lines)
  {
    // The plan is to iterate through all trees, starting in the top-left.
    // If we find a tree, expand out by 1, then 2, then 3, etc. until we hit the edge.
    // This way, we can also skip checking the edge.
    int squares = 0;
    for (int y = 0; y < lines.Length - 1; y++) // Skip the final row
    {
      for (int x = 0; x < lines[y].Length - 1; x++) // Skip the final column
      {
        if (lines[y][x] == '#') // Found a tree
        {
          // Expand inwards from the max
          for (int w = 1; w < lines[y].Length - x; w++)
          {
            for (int h = 0; h < lines.Length - y; h++)
            {
              if (
                NextPosition(lines, x, y, w, h) == '#' &&
                NextPosition(lines, x, y, w - h, h + w) == '#' &&
                NextPosition(lines, x, y, -h, w) == '#'
              )
              {
                squares++;
              }

              // The loop is only meant for part 2!
              if (which != 2)
              {
                break;
              }
            }

            //if (lines[y + width][x] == '#' && lines[y][x + width] == '#' && lines[y + width][x + width] == '#')
            //{
            //  squares++;
            //}
          }
        }
      }
    }
    return squares;
  }

  // Boiler plate runner code
  public static void Main(string[] args)
  {
    string fileName = "input.txt";
    if (args.Length >= 1)
    {
      fileName = args[0] + ".txt";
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