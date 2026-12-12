// Part 1 -
// Given a series of instructions and starting with 2026 as a value,
// what is the final output of the instructions?
//
// Part 2 -
// Given that 2026 is supposed to be the final output, instead of the
// initial input, find all possible inputs that end up equaling 2026.

using System;
using System.Diagnostics;
using System.Collections.Generic;

#nullable enable

public class Range
{
  public long LowerBound { get; set; }
  public long UpperBound { get; set; }

  public long Transform { get; set; }
  // Mod basically indicates if the acc is on the left or right
  //
  // 1: [Lo, Hi] + Transform
  // -1: Transform - [Lo, Hi]
  // Only when Mod is -1 do we need to transform the evaluation
  public int Mod { get; set; }

  public Range(long lo, long hi, long transform = 0)
  {
    LowerBound = lo;
    UpperBound = hi;
    Transform = 0;
  }

  public static Range[] Split(Range toSplit, long pivot)
  {
    return new Range[] {
      new Range(toSplit.LowerBound, pivot),
      new Range(pivot + 1, toSplit.UpperBound)
    };
  }
}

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

  public static long Part2(string[] lines)
  {
    long acc = 2026;
    List<Range> ranges = new List<Range>();
    ranges.Add(new Range(2026, 2026, 0));

    for (int i = lines.Length - 1; i >= 0; i--)
    {
      Command c = new Command(lines[i]);
      List<Range> newRanges = new List<Range>();
      foreach (Range r in ranges)
      {
        //newRanges.Concat(Range.Split(r, 0));
      }
      ranges = newRanges; // Replace the ref
    }

    int total = 0;
    foreach (Range r in ranges)
    {
      total += r.UpperBound - r.LowerBound + 1;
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

    Stopwatch s = new Stopwatch();
    s.Start();
    long output = Part1(lines);
    s.Stop();
    System.Console.WriteLine("Part 1: " + output + " (" + s.Elapsed.Milliseconds + "ms)");

    s.Restart();
    output = Part2(lines);
    s.Stop();
    System.Console.WriteLine("Part 2: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}