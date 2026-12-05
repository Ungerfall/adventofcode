#!/usr/bin/env dotnet run

#:package Microsoft.Extensions.Configuration.UserSecrets@*

#:property UserSecretsId=01a232d1-cc8b-7c72-a3dc-1c12bce5fd27

#:include utils.cs

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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
const int day = 4;
//string[] input = GetInputLines(year, day);
// uncomment to debug sample. Copy and save sample to /year/input/day.sample.txt
string[] input = File.ReadAllLines(Path.Combine(Directory.GetParent(GetScriptPath()).FullName, "input", $"{day}.sample.txt"));

const char UNKNOWN = '?';
part1();
part2();

void fewest(IEnumerable<string> barcodes)
{
    int total = 0;
    foreach (string barcode in barcodes)
    {
        HashSet<char> instructions = new(capacity: 6);
        int unknowns = 0;
        foreach (char ins in barcode)
        {
            if (ins == UNKNOWN)
            {
                unknowns++;
            }
            else
            {
                instructions.Add(ins);
            }
        }

        if (barcode.Length - unknowns <= 1 || instructions.Count <= 1)
        {
            total += 1;
            continue;
        }

        Queue<string> candidates = [];
        foreach (char ins in instructions)
        {
            candidates.Enqueue(ins.ToString());
        }

        int min = barcode.Length;
        while (candidates.Count > 0)
        {
            string candidate = candidates.Dequeue();
            bool valid = true;
            for (int i = 0; i < barcode.Length; i++)
            {
                char left = barcode[i];
                char right = candidate[i % candidate.Length];
                if (left == UNKNOWN)
                {
                    continue;
                }

                if (left != right)
                {
                    foreach (char ins in instructions)
                    {
                        string newCandidate = candidate + ins;
                        if (newCandidate.Length <= barcode.Length)
                        {
                            candidates.Enqueue(candidate + ins);
                        }
                    }

                    valid = false;
                    break;
                }
            }

            if (valid)
            {
                //Console.WriteLine(new{barcode, candidate, valid});
                min = Math.Min(min, candidate.Length);
                break;
            }
        }

        checked { total += min; }
    }

    Console.WriteLine(total);
}
void fewest2(IEnumerable<string> barcodes)
{
    int total = 0;
    foreach (string barcode in barcodes)
    {
        for (int i = 0; i < barcode.Length; i++)
        {
            bool valid = true;
            for (int j = 0; j < barcode.Length; j++)
            {
                char left = barcode[j % (i + 1)];
                char right = barcode[j];
                Console.WriteLine(new{barcode, left, right});
                if (left == UNKNOWN || right == UNKNOWN)
                {
                    continue;
                }

                if (left != right)
                {
                    valid = false;
                    break;
                }
            }

            if (valid)
            {
                Console.WriteLine(i + 1);
                checked { total += (i + 1); }
                break;
            }
        }
    }

    Console.WriteLine(total);
}
void part1()
{
    fewest(input);
}
void part2()
{
    // are there modulo/reminder/GCD solutions?
    fewest2(input);
    //Console.ReadLine();
    //fewest2([string.Concat(input)]);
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
