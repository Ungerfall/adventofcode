#!/usr/bin/env dotnet run

#:package Microsoft.Extensions.Configuration.UserSecrets@*
#:package Dumpify@*

#:property UserSecretsId=01a232d1-cc8b-7c72-a3dc-1c12bce5fd27

#:include utils.cs

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Dumpify;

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
const int day = 7;
string[] input = GetInputLines(year, day);
// uncomment to debug sample. Copy and save sample to /year/input/day.sample.txt
//string[] input = File.ReadAllLines(Path.Combine(Directory.GetParent(GetScriptPath()).FullName, "input", $"{day}.sample.txt"));

part1();
part2();

void part1()
{
    Dictionary<string, (string instruction, Point? location)> objects = [];
    foreach ((int i, string line) in input.Index())
    {
        int whitespace = line.IndexOf(' ');
        string obj = line[0..whitespace];
        objects[obj] = (line, null);
    }

    Point shovel = GetObjectLocation("SHOVEL", objects);
    shovel.Dump();
}
void part2()
{
    Dictionary<string, (string instruction, Point? location)> objects = [];
    foreach ((int i, string line) in input.Index())
    {
        int whitespace = line.IndexOf(' ');
        string obj = line[0..whitespace];
        objects[obj] = (line, null);
    }

    Regex patternFrom = new(@"\w+ is ([-+]\d+),([-+]\d+) from (\w+)");
    Regex patternBetween = new(@"\w+ is between (\w+) and (\w+)");
    foreach (string line in input)
    {
        if (patternFrom.Match(line) is Match { Success: true } mFrom)
        {
            if (!objects.ContainsKey(mFrom.Groups[3].Value))
            {
                $"{mFrom.Groups[3].Value} is missing".Dump();
            }
        }
        else if (patternBetween.Match(line) is Match { Success: true } mBtw)
        {
            string left = mBtw.Groups[1].Value;
            string right = mBtw.Groups[2].Value;
            if (!objects.ContainsKey(left))
            {
                $"{left} is missing".Dump();
            }
            if (!objects.ContainsKey(right))
            {
                $"{right} is missing".Dump();
            }
        }
    }
    /*
    objects.Dump();
    Point X = GetObjectLocation("X", objects);
    X.Dump();
    */
}

Point GetObjectLocation(string obj, Dictionary<string, (string instruction, Point? location)> map)
{
    Regex patternFrom = new(@"\w+ is ([-+]\d+),([-+]\d+) from (\w+)");
    Regex patternBetween = new(@"\w+ is between (\w+) and (\w+)");
    (string instruction, Point? location) = map[obj];
    if (location is not null)
    {
        return location.Value;
    }

    if (instruction.IndexOf("is at") is int isAt and >= 0)
    {
        string[] split = instruction[(isAt + 5)..].Trim().Split(',');
        Point p = new(int.Parse(split[0]), int.Parse(split[1]));
        map[obj] = (instruction, p);
        return p;
    }

    if (patternFrom.Match(instruction) is Match { Success: true } matchFrom)
    {
        int row = int.Parse(matchFrom.Groups[1].Value);
        int col = int.Parse(matchFrom.Groups[2].Value);
        string fromObj = matchFrom.Groups[3].Value;
        Point fromObjLocation = GetObjectLocation(fromObj, map);
        Point p = new(fromObjLocation.row + row, fromObjLocation.col + col);
        map[obj] = (instruction, p);
        return p;
    }

    if (patternBetween.Match(instruction) is Match matchBetween)
    {
        string leftObj = matchBetween.Groups[1].Value;
        string rightObj = matchBetween.Groups[2].Value;
        Point left = GetObjectLocation(leftObj, map);
        Point right = GetObjectLocation(rightObj, map);
        int row = Math.Min(left.row, right.row) + ((int)Math.Abs(left.row - right.row) / 2);
        int col = Math.Min(left.col, right.col) + ((int)Math.Abs(left.col - right.col) / 2);
        Point p = new(row, col);
        map[obj] = (instruction, p);
        return p;
    }

    throw new ArgumentOutOfRangeException("Invalid instruction", nameof(obj));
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
