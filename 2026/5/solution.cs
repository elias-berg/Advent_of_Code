// Part 1 -
// Given a list of possible commands and starting with "0", come up with the complete
// set of numbers that can be reached with AT MOST 3 commands entered.
//
// Part 2 -
// Now we want to find EVERY possible unique number with unlimited key presses.
// The only constraint is that we don't care for numbers >10000 (4 digits).

using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq.Expressions;

public class Entry
{
  public string Command;

  public int Value;

  public string Key
  {
    get => this.Command + this.Value;
  }
}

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

  private static Dictionary<string, Func<int, int>> HydrateCommands(string line)
  {
    // We're going to interpret the lines and have a list of actually hydrated commands using
    // the input. E.g. we don't just have [#], but we'll have an actual number in there.
    Dictionary<string, Func<int, int>> cmds = new Dictionary<string, Func<int, int>>();

    foreach (string command in line.Split(" "))
    {
      string cmd = command.TrimStart('[').TrimEnd(']');
      if (cmd.Length == 1) // #
      {
        int val = int.Parse(cmd);
        cmds.Add(command, (acc) => commands["#"](new int[] { val, acc }));
      }
      else if (cmd[0] == '*' || cmd[0] == '/')
      {
        int val = int.Parse(cmd.Substring(1));
        cmds.Add(command, (acc) => commands["" + cmd[0]](new int[] { val, acc }));
      }
      else if (cmd == "oct" || cmd == "bksp")
      {
        // These are basically just passthroughs
        cmds.Add(command, (acc) => commands[cmd](new int[] { acc }));
      }
      else // ->
      {
        string[] parts = cmd.Split("->");
        int x = int.Parse(parts[0]);
        int y = int.Parse(parts[1]);
        cmds.Add(command, (acc) => commands["->"](new int[] { x, y, acc }));
      }
    }

    return cmds;
  }

  public static int Part1(string line)
  {
    // We'll iterate over all of the commands and then keep track of values we've hit before
    // so we don't double-calculate. Part 2 will likely be some exhaustive graph...
    Dictionary<int, bool> visited = new Dictionary<int, bool>();

    Dictionary<string, Func<int, int>> hydratedCommands = HydrateCommands(line);

    RecurseCombos(0, hydratedCommands, visited, 0);

    int total = 0;
    foreach (int val in visited.Keys)
    {
      total += val;
    }

    return total;
  }

  public static int Part2(string line)
  {
    // The first map is to keep track of commands + int values we've seen before.
    // The keys will be in the format: <command><value>
    // Since the commands are wrapped in square brackets ([]), then
    // we don't need a delimiter.
    Dictionary<string, bool> visited = new Dictionary<string, bool>();

    // The second dictionary is to keep track of unique values we see.
    Dictionary<int, bool> seen = new Dictionary<int, bool>();

    Dictionary<string, Func<int, int>> hydratedCommands = HydrateCommands(line);

    // Now we'll do a BFS on the commands and values
    Queue<Entry> q = new Queue<Entry>();
    foreach (string cmd in hydratedCommands.Keys)
    {
      q.Enqueue(new Entry() { Command = cmd, Value = 0 });
    }

    int total = 0;
    while (q.Count > 0)
    {
      Entry cur = q.Dequeue();
      if (!visited.ContainsKey(cur.Key))
      {
        visited[cur.Key] = true;
        if (!seen.ContainsKey(cur.Value))
        {
          seen[cur.Value] = true;
          total += cur.Value;
        }

        // Process the command!
        int newValue = hydratedCommands[cur.Command](cur.Value);
        if (newValue < 10000)
        {
          foreach (string cmd in hydratedCommands.Keys)
          {
            q.Enqueue(new Entry() { Command = cmd, Value = newValue });
          }
        }
      }
    }

    return total;
  }

  public static void Main(string[] args)
  {
    string fileName = "input.txt";
    if (args.Length == 1)
    {
      fileName = args[0] + ".txt";
    }
    string[] lines = System.IO.File.ReadAllLines(fileName);
    string commandLine = lines[0]; // Only one line for today

    Stopwatch s = new Stopwatch();
    s.Start();
    int output = Part1(commandLine);
    s.Stop();
    System.Console.WriteLine("Part 1: " + output + " (" + s.Elapsed.Milliseconds + "ms)");

    s.Restart();
    output = Part2(commandLine);
    s.Stop();
    System.Console.WriteLine("Part 2: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}