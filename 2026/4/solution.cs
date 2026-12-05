// Part 1 -
// Given a list of "barcodes" that use the symbols r, o, y, g, b, v, and given that '?'
// can represent any of those symbols, determine the size of the smallest subsctring that
// can be used to create each barcode.

using System;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.Data;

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

  private static string NormalizeBarcode(string barcode)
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
      return "-1";
    }
    // Another short-circuit on if the string is all unique characters
    if (idx == normalizedBarcode.Length)
    {
      return "-" + idx;
    }
    return normalizedBarcode + "-" + ("" + idx);
  }

  public static int Part1(string[] lines)
  {
    // Count the number of ?s, the total number of symbols, and the number of unique symbols

    // Memoize unique finds, in the event that we have any repeats
    Dictionary<string, int> map = new Dictionary<string, int>();

    int total = 0;
    List<string> ordered = new List<string>();
    foreach (string line in lines)
    {
      string normalized = NormalizeBarcode(line);
      // Short-circuit on all known strings
      if (normalized.Split('-')[0] == "")
      {
        total += int.Parse(normalized.Split('-')[1]);
      }
      else
      {
        ordered.Add(normalized);
      }
    }
    // Sort the list by the total number of '?' marks in the string
    ordered.Sort((a, b) => a.Count(x => x == '?').CompareTo(b.Count(x => x == '?')));

    foreach (string line in ordered)
    {
      if (!map.ContainsKey(line))
      {
        // Else, do a recursive test using a single instruction to try and find the smallest substring
        string[] parts = line.Split("-");
        string barcode = parts[0];
        int numColors = int.Parse(parts[1]);
        int minSubstringLength = ProcessBarcode(barcode, numColors, "");
        map[line] = minSubstringLength;
      }
      total += map[line];
    }
    return total;
  }

  //public static int Part2(string[] lines) { }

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
    //s.Restart();
    //output = Part2(lines);
    //s.Stop();
    //System.Console.WriteLine("Part 2: " + output + " (" + s.Elapsed.Milliseconds + "ms)");
  }
}