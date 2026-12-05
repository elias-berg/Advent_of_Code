// Part 1 -
// Given a list of "barcodes" that use the symbols r, o, y, g, b, v, and given that '?'
// can represent any of those symbols, determine the size of the smallest subsctring that
// can be used to create each barcode.
//
// Part 2 -
// Turns out it's one big barcode and not a bunch of individual barcodes.

using System;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.Data;

class NormalizedBarcode
{
  public string Barcode;
  public int NumColors;
}

public class Solution
{
  private static bool CheckPattern(string barcode, string pattern)
  {
    for (int i = 0; i < barcode.Length; i++)
    {
      if (barcode[i] != '?' && barcode[i] != pattern[i % pattern.Length])
      {
        return false;
      }
    }
    return true;
  }

  private static int ProcessBarcode(string barcode, int numColors, string acc)
  {
    int min = barcode.Length;

    // Base case: we hit the end of the string.
    if (acc.Length == barcode.Length)
    {
      return min;
    }

    // Only check a pattern that has the minimum length
    if (acc.Length >= numColors && CheckPattern(barcode, acc))
    {
      return acc.Length;
    }

    // Else, try every other combo, but only if the current index is a '?'
    for (int i = 1; i <= numColors; i++)
    {
      int curIdx = acc.Length;
      char curChar = barcode[curIdx];
      int curMin = min; // Default to the min
      if (curChar != '?')
      {
        curMin = ProcessBarcode(barcode, numColors, acc + curChar);
      }
      else
      {
        curMin = ProcessBarcode(barcode, numColors, acc + i);
      }
      if (curMin < min)
      {
        min = curMin;
      }
    }

    return min;
  }

  private static char[] normalized = { '1', '2', '3', '4', '5', '6' }; // roygbv = 6

  private static NormalizedBarcode NormalizeBarcode(string barcode)
  {
    int idx = 0;
    string normalizedBarcode = "";
    Dictionary<char, int> mapping = new Dictionary<char, int>();

    // Trim trailing ? marks since they have no bearing on the repeating substring
    barcode = barcode.TrimEnd('?');
    foreach (char c in barcode)
    {
      if (c == '?')
      {
        normalizedBarcode += '?';
      }
      else if (mapping.ContainsKey(c))
      {
        normalizedBarcode += normalized[mapping[c]];
      }
      else
      {
        normalizedBarcode += normalized[idx];
        mapping[c] = idx;
        idx++;
      }
    }
    // If we only ever mapped one character, then we can summarize it as a single character
    if (idx <= 1)
    {
      return new NormalizedBarcode() { Barcode = "", NumColors = 1 };
    }
    // Another short-circuit on if the string is all unique characters
    if (idx == normalizedBarcode.Length)
    {
      return new NormalizedBarcode() { Barcode = "", NumColors = idx };
    }
    return new NormalizedBarcode() { Barcode = normalizedBarcode, NumColors = idx };
  }

  public static int Part1(string[] lines)
  {
    // Count the number of ?s, the total number of symbols, and the number of unique symbols

    // Memoize unique finds, in the event that we have any repeats
    Dictionary<string, int> map = new Dictionary<string, int>();

    int total = 0;
    List<NormalizedBarcode> ordered = new List<NormalizedBarcode>();
    foreach (string line in lines)
    {
      NormalizedBarcode normalized = NormalizeBarcode(line);
      // Short-circuit on all known strings
      if (normalized.Barcode == "")
      {
        total += normalized.NumColors;
      }
      else
      {
        ordered.Add(normalized);
      }
    }
    // Sort the list by the total number of '?' marks in the string
    ordered.Sort((a, b) => a.Barcode.Count(x => x == '?').CompareTo(b.Barcode.Count(x => x == '?')));

    foreach (NormalizedBarcode normalized in ordered)
    {
      if (!map.ContainsKey(normalized.Barcode))
      {
        int minSubstringLength = ProcessBarcode(normalized.Barcode, normalized.NumColors, "");
        map[normalized.Barcode] = minSubstringLength;
      }
      total += map[normalized.Barcode];
    }
    return total;
  }

  private static bool CheckPattern2(string barcode, string pattern)
  {
    for (int i = 0; i < barcode.Length; i++)
    {
      int j = i % pattern.Length;
      if (barcode[i] != '?' && pattern[j] != '?' && barcode[i] != pattern[j])
      {
        return false;
      }

      // Force-set the value in the pattern if the base has a value at the index.
      if (barcode[i] != '?' && pattern[j] == '?')
      {
        char[] p = pattern.ToCharArray();
        p[j] = barcode[i];
        pattern = new string(p);
      }
    }
    return true;
  }

  public static int Part2(string[] lines)
  {
    string barcode = "";
    foreach (string line in lines)
    {
      barcode += line;
    }
    barcode.TrimEnd('?'); // Minimal time savings, but better than nothing!

    // So here's the plan:
    // First, we need to find the minimum substring that matches USING the '?'.
    // e.g.
    //   o??v???y -> the min substring is "o??v?" since it's the minimal substring that
    //   can be repeated to match the whole string:
    //   o??v???y (original)
    //   o??v?o?? (substring)
    // Once we have a match on the '?'-based substring, THEN we can solve for
    // the missing characters.

    NormalizedBarcode normalized = NormalizeBarcode(barcode);

    // Step 1: Find the minimal '?'-based substring - this may actually just be enough?
    int idx = normalized.NumColors;
    while (idx <= normalized.Barcode.Length)
    {
      string pattern = normalized.Barcode.Substring(0, idx);
      if (CheckPattern2(normalized.Barcode, pattern))
      {
        return pattern.Length;
      }
      idx++;
    }
    return barcode.Length; // Worse case!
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
    int output = Part1(lines);
    s.Stop();
    System.Console.WriteLine("Part 1: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
    s.Restart();
    output = Part2(lines);
    s.Stop();
    System.Console.WriteLine("Part 2: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}