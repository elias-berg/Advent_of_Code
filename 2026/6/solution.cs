// Part 1 -
// Given a bunch of vertex IDs and their corresponding edges and knowing that they make
// some sort of rectangle, return the ID of the element in the middle of the grid.
//
// Part 2 -
// Now we need to actually construct the grid. Given some hard-coded coordinates for
// lights 1, 2, and 3, find out the coordinates for the light with ID 2026.

using System;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;

public class Coordinate
{
  public int Row { get; }
  public int Col { get; }

  public Coordinate(int x, int y)
  {
    this.Col = x;
    this.Row = y;
  }

  override
  public string ToString()
  {
    return $"({Col},{Row})";
  }
}

public class AffineTransformation
{
  public double[,] M { get; }

  public AffineTransformation(
    Coordinate a1,
    Coordinate b1,
    Coordinate c1,
    Coordinate a2,
    Coordinate b2,
    Coordinate c2
  )
  {
    // Origin points (the points in our grid)
    int[,] P = {
      {a1.Col, b1.Col, c1.Col},
      {a1.Row, b1.Row, c1.Row},
      {1, 1, 1},
    };

    // Destination points (what we're translating to)
    int[,] Q = {
      {a2.Col, b2.Col, c2.Col},
      {a2.Row, b2.Row, c2.Row},
      {1, 1, 1},
    };


    // Step 1: Calculate the determinant
    int determinant =
      (a1.Col * (b1.Row - c1.Row)) -
      (b1.Col * (a1.Row - c1.Row)) +
      (c1.Col * (a1.Row - b1.Row));

    // Step 2: Calculate adjugate matrix
    int[,] adj =
    {
        { b1.Row - c1.Row, c1.Col - b1.Col, b1.Col * c1.Row - c1.Col * b1.Row },
        { c1.Row - a1.Row, a1.Col - c1.Col, c1.Col * a1.Row - a1.Col * c1.Row },
        { a1.Row - b1.Row, b1.Col - a1.Col, a1.Col * b1.Row - b1.Col * a1.Row }
    };

    // Step 3: Divide each element by the determinant
    double[,] PInv = new double[3, 3];
    for (int r = 0; r < 3; r++)
    {
      for (int c = 0; c < 3; c++)
      {
        PInv[r, c] = (double)adj[r, c] / determinant;
      }
    }

    // Step 4: Get M!
    M = new double[3, 3];
    for (int r = 0; r < 3; r++)
    {
      for (int c = 0; c < 3; c++)
      {
        for (int k = 0; k < 3; k++)
        {
          M[r, c] += Q[r, k] * PInv[k, c];
        }
      }
    }

    // Debug print M
    for (int r = 0; r < 3; r++)
    {
      for (int c = 0; c < 3; c++)
      {
        M[r, c] = Math.Round(M[r, c], 10);
      }
    }
  }

  public Coordinate TransformPoint(Coordinate c)
  {
    return new Coordinate(
      ((int)M[0, 0] * c.Col) + ((int)M[0, 1] * c.Row) + (int)M[0, 2],
      ((int)M[1, 0] * c.Col) + ((int)M[1, 1] * c.Row) + (int)M[1, 2]
    );
  }
}

public class Vertex
{
  public string ID { get; }

  public Dictionary<string, Vertex> Edges { get; }

  public Vertex(string id)
  {
    ID = id;
    Edges = new Dictionary<string, Vertex>();
  }

  public void AddEdge(Vertex v)
  {
    Edges.Add(v.ID, v);
  }
}

public class Solution
{
  // - The light with ID 1 goes at coordinates 47,30.
  // - The light with ID 2 goes at coordinates 29,59.
  // - The light with ID 3 goes at coordinates 56,35.
  private static Coordinate Coord1 = new Coordinate(47, 30);
  private static Coordinate Coord2 = new Coordinate(29, 59);
  private static Coordinate Coord3 = new Coordinate(56, 35);

  private static Dictionary<string, Vertex> MakeGraph(string[] lines)
  {
    Dictionary<string, Vertex> graph = new Dictionary<string, Vertex>();
    foreach (string line in lines)
    {
      string[] parts = line.Split("-");
      string id = parts[0];
      string[] edges = parts[1].Split(",");
      if (!graph.ContainsKey(id))
      {
        graph[id] = new Vertex(id);
      }
      foreach (string edge in edges)
      {
        if (!graph.ContainsKey(edge))
        {
          graph[edge] = new Vertex(edge);
        }
        graph[id].AddEdge(graph[edge]);
        graph[edge].AddEdge(graph[id]);
      }
    }

    return graph;
  }

  private static string Part2(Dictionary<string, Vertex> graph, List<List<string>> grid)
  {
    // For part 2, we're going to grab the corner we started with and then just iterate through and start giving
    // arbitrary, relative indices.
    // Once we have every vertex mapped, we can compare 1, 2, and 3 with our mapping and then just figure out the
    // transform needed to alter the 2026 position.
    Dictionary<string, Coordinate> mapping = new Dictionary<string, Coordinate>();

    int x = 0;
    int y = 0;
    int curX = 0;
    int curY = 0;
    int curStartIdx = 0;
    for (int depth = 0; depth < grid.Count; depth++)
    {
      int cornerCnt = 0;
      List<string> row = grid[depth];

      // For the very first corner, we determine the orientation of the REST of
      // the grid, so for subsequent depths, we need a corner that is connected to
      // the edges of the first corner.
      if (depth > 0)
      {
        List<string> prevRow = grid[depth - 1];
        string nextCorner = "";
        string edgeId1 = prevRow[(curStartIdx + 1) % prevRow.Count];
        string edgeId1Next = prevRow[(curStartIdx + 2) % prevRow.Count]; // This is to ensure we're going the same direction
        int edgeId2Idx = curStartIdx - 1;
        if (edgeId2Idx < 0)
        {
          edgeId2Idx = prevRow.Count - 1;
        }
        string edgeId2 = prevRow[edgeId2Idx];
        foreach (string edge1EdgeId in graph[edgeId1].Edges.Keys)
        {
          // Looking for the edge both corner-connected edges have in common
          if (!mapping.ContainsKey(edge1EdgeId) && graph[edgeId2].Edges.ContainsKey(edge1EdgeId))
          {
            nextCorner = edge1EdgeId;
          }
        }
        if (nextCorner == "")
        {
          throw new Exception("How did we get here??");
        }
        curStartIdx = row.FindIndex((x) => x == nextCorner);
        // We need to make sure that the next element is in the same direction now, though.
        // If not, we'll just reverse the array and re-get the index.
        string nextNodeId = row[(curStartIdx + 1) % row.Count];
        if (!graph[nextNodeId].Edges.ContainsKey(edgeId1Next))
        {
          row.Reverse();
          curStartIdx = row.FindIndex((x) => x == nextCorner);
        }
        curY = curY + 1; // Increment because we're 1 row deeper
        curX = curX + 1;
      }

      // Now that we're oriented, map the damn perimeter
      for (int p = 0; p < row.Count; p++)
      {
        int curIdx = (p + curStartIdx) % row.Count;
        string curId = row[curIdx];
        mapping.Add(curId, new Coordinate(curX, curY));

        // If we hit a corner, then change direction!
        if (row.Count > 4 && p % (row.Count / 4) == 0)
        {
          switch (cornerCnt)
          {
            case 0:
              y = 1;
              x = 0;
              break;
            case 1:
              y = 0;
              x = 1;
              break;
            case 2:
              y = -1;
              x = 0;
              break;
            case 3:
              y = 0;
              x = -1;
              break;
            default:
              break;
          }
          cornerCnt++;
        }
        curX = curX + x;
        curY = curY + y;
      }
    }

    // This part was really difficult so I shamelessly had AI explian
    // to me how to find the Affine Transformation
    AffineTransformation a = new AffineTransformation(
      mapping["1"],
      mapping["2"],
      mapping["3"],
      Coord1,
      Coord2,
      Coord3
    );

    return a.TransformPoint(mapping["2026"]).ToString();
  }

  public static string Part(int which, string[] lines)
  {
    // For part 1, we're going to do the following:
    // Construct the entire graph via dictionaries, then pick any corner. From there,
    // Always iterate to the next neighbor with the LEAST number of edges, this
    // will cause us to go around the outer edge.
    // After we complete the perimeter, remove all perimeter elements from the graph.
    // Now we have a new graph with a new outer edge to rinse and repeat!
    // Once we're out of elements, our "center" is actually just the middle of the last "perimeter".

    // Construct the graph!
    Dictionary<string, Vertex> graph = MakeGraph(lines);

    // Copy the dictionary into a "notVisited" graph
    Dictionary<string, Dictionary<string, bool>> notVisited = new Dictionary<string, Dictionary<string, bool>>();
    foreach (string id in graph.Keys)
    {
      notVisited[id] = new Dictionary<string, bool>();
      foreach (string edgeId in graph[id].Edges.Keys)
      {
        notVisited[id][edgeId] = true;
      }
    }

    // Instead of a proper grid, this is actually just a list of each bounding rectangle
    // where the highest index list is the middle of the total rectangle.
    List<List<string>> grid = new List<List<string>>();
    grid.Add(new List<string>());

    while (notVisited.Keys.Count > 0)
    {
      string start = notVisited.Keys.ToList().OrderBy((x) => notVisited[x].Values.Count).First();
      string cur = start;
      string? next;

      do
      {
        grid[grid.Count - 1].Add(cur);

        next = notVisited[cur].Keys.ToList().OrderBy((x) => notVisited[x].Values.Count).ToList().FirstOrDefault();
        if (next == null)
        {
          break;
        }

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

    if (which == 1)
    {
      int lastIdx = grid.Count - 1;
      return grid[lastIdx][grid[lastIdx].Count / 2];
    }
    else // which == 2
    {
      return Part2(graph, grid);
    }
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
    string output = Part(1, lines);
    s.Stop();
    System.Console.WriteLine("Part 1: " + output + " (" + s.Elapsed.Milliseconds + "ms)");

    s.Restart();
    output = Part(2, lines);
    s.Stop();
    System.Console.WriteLine("Part 2: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}