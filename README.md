# Max Rain Day Finder

A C# console application that finds the day with the highest rainfall.

## Description

This program analyzes daily rainfall data and identifies which day had the maximum amount of rain. Useful for weather analysis and agricultural planning.

## How It Works

1. Enter the number of days to analyze
2. Enter the rainfall amount for each day
3. The program finds and outputs the day number with the most rain

## Input

- First line: Number of days `N` (1 ≤ N ≤ 100)
- Next N lines: Rainfall amount for each day (0 ≤ value ≤ 1000)

## Output

The day number (1-indexed) with the maximum rainfall.

## Usage

```bash
dotnet run
```

## Example

```
5
10
25
15
25
20
2
```

(Day 2 had the maximum rainfall of 25)

## Files

- `Program.cs` - Main application source code
