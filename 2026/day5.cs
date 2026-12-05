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
        string[] buttons = line.Split(' ');
        HashSet<int> outcomes = [];
        Queue<(int index, int display)> bfs = [];
        for (int i = 0; i < buttons.Length; i++)
        {
            bfs.Enqueue((i, 0));
        }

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
                (int index, int display) = bfs.Dequeue();
                string button = buttons[index];
                Console.WriteLine(new{index, display, button});
                if (button.StartsWith("[*"))
                {
                    display *= int.Parse(button[2..^1]);
                }
                else if (button.StartsWith("[/"))
                {
                    display = (int)Math.Floor(display / double.Parse(button[2..^1]));
                }
                else if (button.IndexOf("->") is var replace && replace >= 0)
                {
                    string from = button[1..replace];
                    string to = button[(replace + 2)..^1];
                    display = int.Parse(Regex.Replace(display.ToString(), from, to));
                }
                else if (button.Equals("[oct]"))
                {
                    display = int.Parse(Convert.ToString(display, 8));
                }
                else if (button.Equals("[bksp]"))
                {
                    string trimmed = display.ToString()[..^1];
                    display = trimmed == string.Empty
                        ? 0
                        : int.Parse(trimmed);
                }
                else
                {
                    if (display == 0)
                    {
                        display = int.Parse(button[1..^1]);
                    }
                    else
                    {
                        int number = int.Parse(button[1..^1]);
                        display =  int.Parse(display.ToString() + number.ToString());
                    }
                }

                outcomes.Add(display);
                for (int j = 0; j < buttons.Length; j++)
                {
                    bfs.Enqueue((j, display));
                }

                Console.WriteLine(new{index, display, button});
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
