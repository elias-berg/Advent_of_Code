# Advent of Code

## Summary

For-fun repository filled with Eli's attempts at solving [Advent of Code](www.adventofcode.com) problems.

### 2026

A C# year to brush up on my skills and maybe even make a New Year's Resolution to do produce something in Unity in 2027.

| Day | Name                   |
| --- | ---------------------- |
| _1_ | [Dusty Shed](./2026/1) |

- Make sure `mono` is installed.
- `cd` into the directory.
- Run `csc solution.cs`.
- Confirm it all compiles!
- Run `mono solution.exe` to see the output.

### 2024

This year, in honor of joining Klaviyo, I wanted to brush up on my Python and incorporate Django. The year is a single django project where each day is a separate app. Each app then has two primary endpoints, for part 1 and part 2.

The Makefile at the root can kick off the web server at `localhost:8000` via

```shell
make 2024
```

#### To Do

- Create a view to query each day and part.
- Add a parameter to the request body to use the sample input.
- Make a generic class to represent a day.
- Auto-generate the links in the view.
- Possibly make each day have its own view to show performance?

### 2022

To approach each problem, I try to use a different language, though not necessarily the best language suited to the task at hand. This is more to practice with multiple languages. For example, [2022 Day 15's solution](./2022/15/solution.clj) made me seriously regret using Clojure as it would have been significantly easier with a language like Python.

Each solution file contains two main parts:

- File reading and parsing, "input.txt"
- The solution to the problem at hand

Also, note that the solution directories also provide "sample_input.txt". This is the input provided by the problem on the Advent of Code site, used for testing solutions.

| Day  | Name                                 | Language   | Day  | Name                                  | Language   |
| ---- | ------------------------------------ | ---------- | ---- | ------------------------------------- | ---------- |
| _1_  | [Calorie Counting](./2022/1)         | Clojure    | _14_ | [Regolith Reservoir](./2022/14)       | Node.js    |
| _2_  | [Rock, Paper, Scissors](./2022/2)    | Python     | _15_ | [Beacon Exclusion Zone](./2022/15)    | Clojure    |
| _3_  | [Rucksack Reorganization](./2022/3)  | Javascript | _16_ | [Proboscidea Volcanium](./2022/16)    | C#         |
| _4_  | [Camp Cleanup](./2022/4)             | Java       | _17_ | [Pyroclastic Flow](./2022/17)         | Typescript |
| _5_  | [Supply Stacks](./2022/5)            | Javascript | _18_ | [Boiling Boulders](./2022/18)         | Python     |
| _6_  | [Tuning Trouble](./2022/6)           | M          | _19_ | [Not Enough Minerals](./2022/19)      | Go         |
| _7_  | [No Space Left On Device](./2022/7)  | Clojure    | _20_ | [Grove Positioning System](./2022/20) | Java       |
| _8_  | [Treetop Tree House](./2022/8)       | Python     | _21_ | [Monkey Math](./2022/21)              | Javascript |
| _9_  | [Rope Bridge](./2022/9)              | C#         | _22_ | [Monkey Map](./2022/22)               | C++        |
| _10_ | [Cathode-Ray Tube](./2022/10)        | C          | _23_ | [Unstable Diffusion](./2022/23)       | C#         |
| _11_ | [Monkey in the Middle](./2022/11)    | Java       | _24_ | [Blizzard Basin](./2022/24)           | Go         |
| _12_ | [Hill Climbing Algorithm](./2022/12) | Go         | _25_ | [Full of Hot Air](./2022/25)          | Clojure    |
| _13_ | [Distress Signal](./2022/13)         | Python     |

#### Running the solutions

- `cd` into the solution you want to run.
- Follow the steps in the README.md for that directory!

### 2021

I actually started this year after I completed 2022, so it's continuation of the pattern of using any language I felt like for each problem.

| Day | Name                           | Language |
| --- | ------------------------------ | -------- |
| _1_ | [Sonar Sweep](./2021/1)        | Clojure  |
| _2_ | [Dive!](./2021/2)              | Go       |
| _3_ | [Binary Diagnostic](./2021/3)  | Python   |
| _4_ | [Giant Squid](./2021/4)        | C#       |
| _5_ | [Hydrothermal Vents](./2021/5) | Rust     |

### Scripts

There's also a scripts directory that provides the following script(s) and how to run them:

`python3 ./scripts/create_template.py`

**Important Note:** This script is only meant for 2022 and 2021. It doesn't (yet?) have special handling for 2024 where days are new django apps.

_Creates a template for the year and day of the problem to solve and language I'll try to use._

## To Do

- Add boilerplate code for each language, namely C# for 2026.
- Add a make command to quickly compile and run solutions rather than `cd`-overload.
