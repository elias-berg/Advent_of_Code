// Part 1 -
// Given a bunch of vertex IDs and their corresponding edges and knowing that they make
// some sort of rectangle, return the ID of the element in the middle of the grid.

using System;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;

public class Solution
{
  public static string Part1(string[] lines)
  {
    // For part 1, we're going to do the following:
    // Construct the entire graph via dictionaries, then pick any corner. From there,
    // Always iterate to the next neighbor with the LEAST number of edges, this
    // will cause us to go around the outer edge.
    // After we complete the perimeter, remove all perimeter elements from the graph.
    // Now we have a new graph with a new outer edge to rinse and repeat!
    // Once we're out of elements, our "center" is actually just the middle of the last "perimeter".

    // Construct the graph!
    Dictionary<string, Dictionary<string, bool>> notVisited = new Dictionary<string, Dictionary<string, bool>>();
    foreach (string line in lines)
    {
      string[] parts = line.Split("-");
      string id = parts[0];
      string[] edges = parts[1].Split(",");
      if (!notVisited.ContainsKey(id))
      {
        notVisited[id] = new Dictionary<string, bool>();
      }
      foreach (string edge in edges)
      {
        if (!notVisited.ContainsKey(edge))
        {
          notVisited[edge] = new Dictionary<string, bool>();
        }
        notVisited[id][edge] = true;
        notVisited[edge][id] = true;
      }
    }

    // Instead of a proper grid, this is actually just a list of each bounding rectangle
    // where the highest index list is the middle of the total rectangle.
    List<List<string>> grid = new List<List<string>>();
    grid.Add(new List<string>());

    while (notVisited.Keys.Count > 0)
    {
      // Find a corner
      string start = notVisited.Keys.ToList().OrderBy((x) => notVisited[x].Values.Count).First();
      string cur = start;
      string next = "";

      do
      {
        grid[grid.Count - 1].Add(cur);

        List<string> nexts = notVisited[cur].Keys.ToList().OrderBy((x) => notVisited[x].Values.Count).ToList();
        if (nexts.Count == 0)
        {
          break;
        }
        next = nexts[0];
        // Burn the bridge so we never look backwards
        notVisited[next].Remove(cur);
        cur = next;
      } while (cur != start);

      // We've gone around the entire outer edge, so now we need to clean up all
      // edges and restart to create a new outer edge of the rectangle
      foreach (string toRemove in grid[grid.Count - 1])
      {
        foreach (string neighbor in notVisited[toRemove].Keys)
        {
          if (notVisited.ContainsKey(neighbor))
          {
            notVisited[neighbor].Remove(toRemove);
          }
        }
        notVisited.Remove(toRemove);
      }

      // Start the next inner rectangle!
      if (notVisited.Keys.Count > 0)
      {
        grid.Add(new List<string>());
      }
    }

    int lastIdx = grid.Count - 1;
    return grid[lastIdx][grid[lastIdx].Count / 2];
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