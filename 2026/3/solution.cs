// Part 1 -
// You're given a 2D array of tree locations (# == tree, . == empty).
// Find out how many squares of trees there are where a square is just one tree at each of 4 corners.

using System;
using System.Diagnostics;
using System.Collections.Generic;

// Main method/class wrapper
public class Solution
{
  public static int Part1(string[] lines)
  {
    int max = lines.Length - 1; // Assuming the input is a square, too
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
          int limiter = Math.Max(y, x);
          for (int offset = max - limiter; offset > 0; offset--)
          {
            if (lines[y + offset][x] == '#' && lines[y][x + offset] == '#' && lines[y + offset][x + offset] == '#')
            {
              squares++;
            }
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
    int output = Part1(lines);
    s.Stop();
    System.Console.WriteLine("Part 1: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
    //s.Restart();
    //output = Part2(lines);
    //s.Stop();
    //System.Console.WriteLine("Part 2: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}