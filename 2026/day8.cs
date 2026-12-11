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
const int day = 8;
string[] input = GetInputLines(year, day);
// uncomment to debug sample. Copy and save sample to /year/input/day.sample.txt
//string[] input = File.ReadAllLines(Path.Combine(Directory.GetParent(GetScriptPath()).FullName, "input", $"{day}.sample.txt"));

part1();
part2();

void part1()
{
    string seed = input[0][6..];
    int passwordStart = int.Parse(input[1][(input[1].IndexOf(':') + 1)..]);
    int passwordLen = int.Parse(input[2][(input[2].IndexOf(':') + 1)..]);

    int size = passwordStart + passwordLen + seed.Length + 64;
    Span<char> buffer = stackalloc char[size];
    seed.CopyTo(buffer);
    int step = 1;
    int len = seed.Length;
    while (len < (passwordStart + passwordLen))
    {
        Span<char> source = stackalloc char[step];
        buffer.Slice(step - 1, step).CopyTo(source);
        source.Reverse();
        Span<char> destination = buffer.Slice(len, step);
        source.CopyTo(destination);
        (len, step, size, source.ToString(), buffer.ToString()).Dump();
        len += step;
        step++;
    }

    buffer.Slice(passwordStart - 1, passwordLen).ToString().Dump();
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
