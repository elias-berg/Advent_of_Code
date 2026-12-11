using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq.Expressions;

#nullable enable

// A command is A OP B [if acc CondOp CondVal]
public class Command
{
  public string Base { get; set; }
  public long Val { get; set; }
  // Positive/negative modifier for acc
  public int Mod { get; set; }

  public char? Cond { get; set; }
  public long CondVal { get; set; }

  public Command(string line)
  {
    line = line.Replace("acc = ", "");
    Base = line;

    string[] parts = line.Split(" if acc ");
    GetOpVal(parts[0]);

    if (parts.Length > 1)
    {
      GetCond(parts[1]);
    }
  }

  private void GetOpVal(string part)
  {
    // The op is after the next space
    string[] vals = part.Split(" + ");
    // It's a plus op!
    if (vals.Length == 2)
    {
      if (vals[0] == "acc") // acc + Val
      {
        Val = long.Parse(vals[1]);
      }
      else // Val + acc
      {
        Val = long.Parse(vals[0]);
      }
      Mod = 1;
    }
    else
    {
      vals = part.Split(" - ");
      if (vals[0] == "acc") // acc - Val
      {
        Val = long.Parse(vals[1]);
        Val *= -1;
        Mod = 1;
      }
      else // Val - acc
      {
        Val = long.Parse(vals[0]);
        Mod = -1;
      }
    }
  }

  private void GetCond(string part)
  {
    string[] subParts = part.Split(" ");
    Cond = subParts[0][0];
    CondVal = long.Parse(subParts[1]);
  }

  public long Evaluate(long acc)
  {
    if (Cond != null)
    {
      if (Cond == '<' && acc >= CondVal)
      {
        return acc;
      }
      else if (Cond == '>' && acc <= CondVal)
      {
        return acc;
      }
    }
    return (Mod * acc) + Val;
  }
}

public class Solution
{
  public static long Part1(string[] lines)
  {
    long acc = 2026;
    // Evaluate each command, one by one
    foreach (string line in lines)
    {
      Command c = new Command(line);
      acc = c.Evaluate(acc);
    }

    return acc;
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