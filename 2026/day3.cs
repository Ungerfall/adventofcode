#!/usr/bin/env dotnet run

#:package Microsoft.Extensions.Configuration.UserSecrets@*

#:property UserSecretsId=01a232d1-cc8b-7c72-a3dc-1c12bce5fd27

using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Configuration;

/*
  !!! Set adventofcode_ga and adventofcode_session in dotnet user-secrets
  dotnet user-secrets set "adventofcode_ga" "<secret>" --id 01a232d1-cc8b-7c72-a3dc-1c12bce5fd27
  dotnet user-secrets set "adventofcode_session" "<secret>" --id 01a232d1-cc8b-7c72-a3dc-1c12bce5fd27
  
  folder structure
  
  📦root
   ┣ 📂2021
   ┃ ┣ 📂input
   ┃ ┃ ┗ 📜1.txt
   ┃ ┗ 📜day1.cs
   ┗ 📜template.cs
*/

const int year = 2026;
const int day = 3;
//string[] input = GetInputLines(year, day);
// uncomment to debug sample. Copy and save sample to /year/input/day.sample.txt
string[] input = File.ReadAllLines(Path.Combine(Directory.GetParent(GetScriptPath()).FullName, "input", $"{day}.sample.txt"));

int rows = input.Length;
int cols = input[0].Length;
char TREE = '#';
part1();
part2();

void part1()
{
    int count = 0;
    for (int row = 0; row < rows - 1; row++)
    {
        List<int> trees = [];
        for (int col = 0; col < cols; col++)
        {
            if (input[row][col] == TREE)
            {
                trees.Add(col);
            }
        }

        for (int left = 0; left < trees.Count - 1; left++)
        {
            for (int right = left + 1; right < trees.Count; right++)
            {
                int leftTree = trees[left];
                int rightTree = trees[right];
                int sideLen = rightTree - leftTree;
                int bottomRow = row + sideLen;
                if (bottomRow >= rows)
                {
                    continue;
                }

                if (input[bottomRow][leftTree] == TREE && input[bottomRow][rightTree] == TREE)
                {
                    count++;
                }
            }
        }
    }

    Console.WriteLine(count);
}
void part2()
{
    List<(int row, int col)> trees = [];
    HashSet<(
            int leftRow,
            int leftCol,
            int rightRow,
            int rightCol,
            int bottomLeftRow,
            int bottomLeftCol,
            int bottomRightRow,
            int bottomRightCol)> squares = [];
    for (int row = 0; row < rows; row++)
    {
        for (int col = 0; col < cols; col++)
        {
            if (input[row][col] == TREE)
            {
                trees.Add((row, col));
            }
        }
    }

    for (int i = 0; i < trees.Count; i++)
    {
        (int leftTopRow, int leftTopCol) = trees[i];
        for (int j = 0; j < trees.Count; j++)
        {
            if (i == j)
            {
                continue;
            }

            (int rightTopRow, int rightTopCol) = trees[j];
            if (rightTopRow < leftTopRow || rightTopCol < leftTopCol)
            {
                continue;
            }

            int sideRowLen = rightTopCol - leftTopCol;
            int sideColLen = rightTopRow - leftTopRow;
            int leftBottomRow = leftTopRow + sideRowLen;
            int leftBottomCol = leftTopCol - sideColLen;
            int rightBottomRow = rightTopRow + sideRowLen;
            int rightBottomCol = rightTopCol - sideColLen;
            if (leftBottomRow >= rows || leftBottomCol < 0 || rightBottomRow >= rows || rightBottomCol < 0)
            {
                continue;
            }

            if (input[leftBottomRow][leftBottomCol] == TREE && input[rightBottomRow][rightBottomCol] == TREE)
            {
                squares.Add((
                            leftTopRow,
                            leftTopCol,
                            rightTopRow,
                            rightTopCol,
                            leftBottomRow,
                            leftBottomCol,
                            rightBottomRow,
                            rightBottomCol));
            }
        }
    }

    foreach (var t in squares)
    {
        Console.WriteLine(t);
    }

    Console.WriteLine(squares.Count);
}

static string GetScriptPath([CallerFilePath] string path = "") => path;

static string[] GetInputLines(int year, int day)
{
    Debug.Assert(year <= DateTime.Now.Year);
    Debug.Assert(day > 0 && day <= 25);
    var root = Directory.GetParent(GetScriptPath());
    var inputDir = Directory.CreateDirectory(Path.Combine(root.FullName, "input"));
    var input = Path.Combine(inputDir.FullName, $"{day}.txt");
    if (File.Exists(input))
    {
        return File.ReadLines(input).ToArray();
    }
    else
    {
        Console.WriteLine("Loaded from internet.");
        IConfigurationRoot config = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .Build();

        using System.Net.Http.HttpClient c = new();
        string ga = config["adventofcode_ga"] ?? throw new ArgumentException("adventofcode_ga is not set");
        string session = config["adventofcode_session"] ?? throw new ArgumentException("adventofcode_session is not set");
        c.DefaultRequestHeaders.Add("cookie", "_ga=" + ga + "; session=" + session);
        string uri = $"https://adventofcode.com/{year}/day/{day}/input";
        var content = c.GetAsync(uri).ConfigureAwait(false).GetAwaiter().GetResult().Content;
        using (StreamWriter sw = new(input))
        {
            content.CopyTo(sw.BaseStream, null, CancellationToken.None);
        }

        return File.ReadLines(input).ToArray();
    }
}
