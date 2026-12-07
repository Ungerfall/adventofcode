#!/usr/bin/env dotnet run

#:package Microsoft.Extensions.Configuration.UserSecrets@*

#:property UserSecretsId=01a232d1-cc8b-7c72-a3dc-1c12bce5fd27

#:include utils.cs

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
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
const int day = 5;
string[] input = GetInputLines(year, day);
// uncomment to debug sample. Copy and save sample to /year/input/day.sample.txt
//string[] input = File.ReadAllLines(Path.Combine(Directory.GetParent(GetScriptPath()).FullName, "input", $"{day}.sample.txt"));


part1();
part2();

void part1()
{
    foreach (string line in input)
    {
        Button[] buttons = line
            .Split(' ')
            .Select(x =>
            {
                (string type, int? p1, int? p2) = x switch
                {
                    var btn when btn.StartsWith("[*") => ("MUL", int.Parse(btn[2..^1]), (int?)null),
                    var btn when btn.StartsWith("[/") => ("DIV", int.Parse(btn[2..^1]), (int?)null),
                    var btn when btn.IndexOf("->") is var replace && replace >= 0
                        => ("REPLACE", int.Parse(btn[1..replace]), int.Parse(btn[(replace + 2)..^1])),
                    "[oct]" => ("OCT", (int?)null, (int?)null),
                    "[bksp]" => ("BKSP", (int?)null, (int?)null),
                    var btn when btn.StartsWith('[') => ("PUSH", int.Parse(btn[1..^1]), (int?)null),
                    _ => throw new InvalidOperationException("Unknown button")
                };

                Button b = type switch
                {
                    "PUSH" => new(type, p1, p2, d => int.Parse(d.ToString() + p1.ToString())),
                    "MUL" => new(type, p1, p2, d => d * p1!.Value),
                    "DIV" => new(type, p1, p2, d => (int)Math.Floor(d / (double)p1!.Value)),
                    "REPLACE" => new(type, p1, p2, d => int.Parse(Regex.Replace(d.ToString(), p1!.Value.ToString(), p2!.Value.ToString()))),
                    "OCT" => new(type, p1, p2, d => int.Parse(Convert.ToString(d, 8))),
                    "BKSP" => new(type, p1, p2, d =>
                            {
                                string trimmed = d.ToString()[..^1];
                                return trimmed == string.Empty
                                    ? 0
                                    : int.Parse(trimmed);
                            }),
                    _ => throw new InvalidOperationException("Unknown button type")
                };

                return b;
            })
        .ToArray();

        HashSet<int> outcomes = [];
        Queue<int> bfs = [];
        bfs.Enqueue(0);
        int depth = 1;
        while (bfs.Count > 0)
        {
            if (depth > 3)
            {
                break;
            }

            int count = bfs.Count;
            for (int i = 0; i < count; i++)
            {
                int display = bfs.Dequeue();
                Console.WriteLine(new { display });

                foreach (Button btn in buttons)
                {
                    int newDisplay = btn.Press(display);
                    Console.WriteLine(new{depth, newDisplay, btn.Type});
                    if (outcomes.Add(newDisplay))
                    {
                        bfs.Enqueue(newDisplay);
                    }
                }
            }

            depth++;
        }

        Console.WriteLine(outcomes.Sum());
    }
}
void part2()
{
    foreach (string line in input)
    {
        Button[] buttons = line
            .Split(' ')
            .Select(x =>
            {
                (string type, int? p1, int? p2) = x switch
                {
                    var btn when btn.StartsWith("[*") => ("MUL", int.Parse(btn[2..^1]), (int?)null),
                    var btn when btn.StartsWith("[/") => ("DIV", int.Parse(btn[2..^1]), (int?)null),
                    var btn when btn.IndexOf("->") is var replace && replace >= 0
                        => ("REPLACE", int.Parse(btn[1..replace]), int.Parse(btn[(replace + 2)..^1])),
                    "[oct]" => ("OCT", (int?)null, (int?)null),
                    "[bksp]" => ("BKSP", (int?)null, (int?)null),
                    var btn when btn.StartsWith('[') => ("PUSH", int.Parse(btn[1..^1]), (int?)null),
                    _ => throw new InvalidOperationException("Unknown button")
                };

                Button b = type switch
                {
                    "PUSH" => new(type, p1, p2, d => int.Parse(d.ToString() + p1.ToString())),
                    "MUL" => new(type, p1, p2, d => d * p1!.Value),
                    "DIV" => new(type, p1, p2, d => (int)Math.Floor(d / (double)p1!.Value)),
                    "REPLACE" => new(type, p1, p2, d => int.Parse(Regex.Replace(d.ToString(), p1!.Value.ToString(), p2!.Value.ToString()))),
                    "OCT" => new(type, p1, p2, d => int.Parse(Convert.ToString(d, 8))),
                    "BKSP" => new(type, p1, p2, d =>
                            {
                                string trimmed = d.ToString()[..^1];
                                return trimmed == string.Empty
                                    ? 0
                                    : int.Parse(trimmed);
                            }),
                    _ => throw new InvalidOperationException("Unknown button type")
                };

                return b;
            })
        .ToArray();

        Queue<int> bfs = [];
        HashSet<int> seen = [];
        bfs.Enqueue(0);
        while (bfs.Count > 0)
        {
            int display = bfs.Dequeue();
            foreach (Button btn in buttons)
            {
                //Console.WriteLine((display, btn.Type, btn.Placeholder1, btn.Placeholder2));
                int newValue = btn.Press(display);
                newValue = (newValue <= 9999) ? newValue : display;

                if (seen.Add(newValue))
                {
                    bfs.Enqueue(newValue);
                }
            }
        }

        Console.WriteLine(seen.Sum());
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

record struct Button(string Type, int? Placeholder1, int? Placeholder2, Func<int, int> Press);
