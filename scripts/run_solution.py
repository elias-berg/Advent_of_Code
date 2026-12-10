import os
import sys

from utils import getInput

##############
# Script Start

cwd = os.getcwd()
if str.find(cwd, "Advent_of_Code") == -1:
  print("Run the script from the root directory!")

# TODO: Support command line args
if len(sys.argv) != 1:
  print("Multiple arguments not supported at this time.")

print("==== Run Solution ====")
print("Enter \"quit\" to leave the program at any point.\n")

#############################
# Get the year and day to run

# Year

years_src = list(filter(lambda y: y[0] == '2', os.listdir(".")))
years = list(map(int, years_src))
# 2024 is special
years.remove(2024)
years.sort()

year = getInput(f"What year?\n{years}\n", years)

# Day

days = list(map(int, os.listdir(f"./{year}")))
days.sort()

day = getInput(f"Whay day?\n{days}\n", days)

###########################################################
# Determine the solution file and from there compile & run!