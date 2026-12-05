// Part 1 -
// Given a list of possible commands and starting with "0", come up with the complete
// set of numbers that can be reached with AT MOST 3 commands entered.

using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq.Expressions;

public class Solution
{
  // The inputs will all be in integer arrays where the last index should ALWAYS be the accumulator.
  private static Dictionary<string, Func<int[], int>> commands = new Dictionary<string, Func<int[], int>>
  {
    {"#", (x) => (x[1] * 10) + x[0]},
    {"*", (x) => x[0] * x[1]},
    {"/", (x) => x[1] / x[0]},
    {"->", (x) => int.Parse(x[2].ToString().Replace(("" + x[0])[0], ("" + x[1])[0]))},
    {"oct", (x) => int.Parse(Convert.ToString(x[0], 8))},
    {"bksp", (x) => x[0] / 10}
  };

  private static void RecurseCombos(int acc, Dictionary<string, Func<int, int>> hydratedCommands, Dictionary<int, bool> visited, int depth)
  {
    if (depth == 3)
    {
      return;
    }

    foreach (string key in hydratedCommands.Keys)
    {
      int tmp = hydratedCommands[key](acc);
      RecurseCombos(tmp, hydratedCommands, visited, depth + 1);
      visited[tmp] = true;
    }
  }

  public static int Part1(string[] lines)
  {
    // We're going to interpret the lines and have a list of actually hydrated commands using
    // the input. E.g. we don't just have [#], but we'll have an actual number in there.
    Dictionary<string, Func<int, int>> hydratedCommands = new Dictionary<string, Func<int, int>>();

    // We'll iterate over all of the commands and then keep track of values we've hit before
    // so we don't double-calculate. Part 2 will likely be some exhaustive graph...
    Dictionary<int, bool> visited = new Dictionary<int, bool>();

    string line = lines[0]; // We only have 1 line for this day
    foreach (string command in line.Split(" "))
    {
      string cmd = command.TrimStart('[').TrimEnd(']');
      if (cmd.Length == 1) // #
      {
        int val = int.Parse(cmd);
        hydratedCommands.Add(command, (acc) => commands["#"](new int[] { val, acc }));
      }
      else if (cmd[0] == '*' || cmd[0] == '/')
      {
        int val = int.Parse(cmd.Substring(1));
        hydratedCommands.Add(command, (acc) => commands["" + cmd[0]](new int[] { val, acc }));
      }
      else if (cmd == "oct" || cmd == "bksp")
      {
        // These are basically just passthroughs
        hydratedCommands.Add(command, (acc) => commands[cmd](new int[] { acc }));
      }
      else // ->
      {
        string[] parts = cmd.Split("->");
        int x = int.Parse(parts[0]);
        int y = int.Parse(parts[1]);
        hydratedCommands.Add(command, (acc) => commands["->"](new int[] { x, y, acc }));
      }
    }

    RecurseCombos(0, hydratedCommands, visited, 0);

    int total = 0;
    foreach (int val in visited.Keys)
    {
      total += val;
    }

    return total;
  }

  public static int Part2(string[] lines) { return 0; }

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
    int output = Part1(lines);
    s.Stop();
    System.Console.WriteLine("Part 1: " + output + " (" + s.Elapsed.Milliseconds + "ms)");

    s.Restart();
    output = Part2(lines);
    s.Stop();
    System.Console.WriteLine("Part 2: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}