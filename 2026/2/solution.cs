// Part 1 -
// Waypoints are in a repeating pattern of colors: red, orange, yellow, green, blue, violet.
// Given a string of waypoints a robot is to go to, determine how many waypoints the robot passes.
//
// Part 2 -
// Rearrange the waypoints in the instructions to maximize the distance the robot travels.

using System;
using System.Diagnostics;
using System.Collections.Generic;

// Main method/class wrapper
public class Solution
{
  private static string WAYPOINTS = "roygbv"; // Repeating pattern of waypoints (red, orange, yellow, green, blue, violet)

  public static int Part1(string[] lines)
  {
    string instructions = lines[0]; // Only one line in this program!

    // First, make a map of all the distances to each waypoint in the repeating pattern
    int cycleLength = WAYPOINTS.Length;
    Dictionary<char, int> waypointPositions = new Dictionary<char, int>();
    for (int i = 0; i < WAYPOINTS.Length; i++)
    {
      waypointPositions[WAYPOINTS[i]] = i;
    }

    // Now, iterate through the instructions and calculate the total distance traveled
    int dist = 0;
    int position = 0; // Start at the beginning of the waypoint pattern
    for (int i = 0; i < instructions.Length; i++)
    {
      char nextWaypoint = instructions[i];
      int nextPosition = waypointPositions[nextWaypoint];
      // If less than or equal to the current position, we need to wrap around the cycle
      if (nextPosition <= position)
      {
        dist += (cycleLength - position) + nextPosition; // Wrap around
      }
      else
      {
        dist += nextPosition - position; // Move forward in the cycle
      }
      position = nextPosition; // Update the current position
    }
    return dist; // Return the total distance traveled
  }

  public static int Part2(string[] lines)
  {
    string instructions = lines[0]; // Only one line in this program!
    // We basically just need to sort the instructions:
    // - 'r' should always be first
    // - 'v' is next as a distance of 5 from 'r'
    // - 'b' is next as a distance of 5 from 'v'
    // ... and so on, so basically just reorder  the instructions in reverse order of the WAYPOINTS string, starting with 'r'

    List<char> sortedInstructions = new List<char>(instructions);
    sortedInstructions.Sort((a, b) =>
    {
      int distA = WAYPOINTS.IndexOf(a);
      int distB = WAYPOINTS.IndexOf(b);
      // 'r' is treated with priority
      if (distA == 0) distA = 7;
      if (distB == 0) distB = 7;
      return distB.CompareTo(distA); // Sort in reverse order of distance from 'r
    }
    ); // Sort in reverse order of WAYPOINTS

    return Part1(new string[] { new string(sortedInstructions.ToArray()) }); // Reuse Part1 to calculate the distance of the sorted instructions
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
      else if (args[0] == "-sample2")
      {
        fileName = "sample_input2.txt";
      }
    }
    string[] lines = System.IO.File.ReadAllLines(fileName);


    Stopwatch s = new Stopwatch();
    s.Start();
    int output = Part1(lines);
    s.Stop();
    System.Console.WriteLine("Part 1: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
    s.Restart();
    output = Part2(lines);
    s.Stop();
    System.Console.WriteLine("Part 2: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}