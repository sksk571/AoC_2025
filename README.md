# Advent of Code 2025 Solutions

This repository contains solutions to [Advent of Code 2025](https://adventofcode.com/2025) challenges, implemented in multiple programming languages.

## Languages

- **C#** - Primary implementation language
- **Zig** - Alternative implementation for selected challenges

## Project Structure

The repository follows a naming convention where each solution file corresponds to a specific day's challenge:

```
AoC_XX_<ChallengeName>.<extension>
```

Where:
- `XX` is the day number (01-25)
- `<ChallengeName>` is a descriptive name for that day's puzzle
- `<extension>` is either `.cs` (C#) or `.zig` (Zig)

## Completed Challenges

| Day | Challenge Name   | C# | Zig |
|-----|------------------|:--:|:---:|
| 01  | Entrance         | ✅  | ✅   |
| 02  | GiftShop         | ✅  | ✅   |
| 03  | Lobby            | ✅  | ✅   |
| 04  | Forklift         | ✅  | ✅   |
| 05  | Cafeteria        | ✅  | ❌   |
| 06  | TrashCompactor   | ✅  | ❌   |

## Running the Solutions

### C# Solutions

C# solutions can be run using the .NET CLI or any C# compiler:

```bash
# Using dotnet-script or similar
dotnet-script AoC_01_Entrance.cs

# Or compile and run with csc
csc AoC_01_Entrance.cs
./AoC_01_Entrance.exe
```

### Zig Solutions

Zig solutions can be run using the Zig compiler:

```bash
# Compile and run
zig run AoC_01_Entrance.zig

# Or build executable
zig build-exe AoC_01_Entrance.zig
./AoC_01_Entrance
```

## Input Data

Solutions expect an `input.txt` file in the same directory, containing the puzzle input for the corresponding challenge.

## Solution Approach

Each solution typically includes:
- **Part 1**: Solution to the first part of the daily challenge
- **Part 2**: Solution to the second part (usually a variation or extension)

The code is structured to read from `input.txt`, process the data according to the challenge requirements, and output the results to the console.

## Requirements

- **C#**: .NET SDK (6.0 or later recommended)
- **Zig**: Zig compiler (0.11.0 or later recommended)

## License

This is a personal project for solving Advent of Code challenges. Feel free to use the code as reference for your own learning.

## Progress

🎄 **6/25** days completed

---

*Advent of Code is an annual event created by [Eric Wastl](http://was.tl/)*
