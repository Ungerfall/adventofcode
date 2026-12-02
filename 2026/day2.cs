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
const int day = 2;
string[] input = GetInputLines(year, day);
// uncomment to debug sample. Copy and save sample to /year/input/day.sample.txt
//string[] input = File.ReadAllLines(Path.Combine(Directory.GetParent(GetScriptPath()).FullName, "input", $"{day}.sample.txt"));
//

const char R = 'r';
const char O = 'o';
const char Y = 'y';
const char G = 'g';
const char B = 'b';
const char V = 'v';
Dictionary<char, int> Pattern = new()
{
    [R] = 0,
    [O] = 1,
    [Y] = 2,
    [G] = 3,
    [B] = 4,
    [V] = 5
};

part1();
part2();

void part1()
{

    foreach (string line in input)
    {
        int currentPos = 0;
        long steps = 0L;
        foreach (char ch in line)
        {
            //int currentPosDebug = currentPos;
            int target = Pattern[ch];
            int nextPos = target;
            if (currentPos < target)
            {
                steps += nextPos - currentPos;
            }
            else
            {
                steps += 6 - currentPos + nextPos;
            }

            currentPos = nextPos;

            //Console.WriteLine(new{target, currentPosDebug, currentPos, steps});
        }

        Console.WriteLine(steps);
    }
}
void part2()
{
    foreach (string line in input)
    {
        char[] sorted = line.ToArray();
        Array.Sort(sorted, (x, y) =>
                {
                    int xWeight = Pattern[x];
                    int yWeight = Pattern[y];
                    xWeight = xWeight == 0 ? 6 : xWeight;
                    yWeight = yWeight == 0 ? 6 : yWeight;

                    return yWeight.CompareTo(xWeight);
                });

        int currentPos = 0;
        long steps = 0L;
        Console.WriteLine(new string(sorted));
        foreach (char ch in sorted)
        {
            //int currentPosDebug = currentPos;
            int target = Pattern[ch];
            int nextPos = target;
            if (currentPos < target)
            {
                steps += nextPos - currentPos;
            }
            else
            {
                steps += 6 - currentPos + nextPos;
            }

            currentPos = nextPos;

            //Console.WriteLine(new{target, currentPosDebug, currentPos, steps});
        }

        Console.WriteLine(steps);
    }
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
