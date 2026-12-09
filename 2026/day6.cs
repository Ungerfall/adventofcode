#!/usr/bin/env dotnet run

#:package Microsoft.Extensions.Configuration.UserSecrets@*

#:property UserSecretsId=01a232d1-cc8b-7c72-a3dc-1c12bce5fd27

#:include utils.cs

using System.Buffers;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using static AdventOfCode2026Extensions;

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
const int day = 6;
string[] input = GetInputLines(year, day);
// uncomment to debug sample. Copy and save sample to /year/input/day.sample.txt
//string[] input = File.ReadAllLines(Path.Combine(Directory.GetParent(GetScriptPath()).FullName, "input", $"{day}.sample.txt"));

part1();
part2();

void part1()
{
    Regex pattern = new(@"\d+");
    Span<int> ids = stackalloc int[16];
    Dictionary<int, HashSet<int>> lights = [];
    int i = 0;
    foreach (ReadOnlySpan<char> line in input)
    {
        i = 0;
        foreach (var match in pattern.EnumerateMatches(line))
        {
            ids[i] = int.Parse(line.Slice(match.Index, match.Length));
            i++;
        }

        int len = i;
        int from = ids[0];
        ref HashSet<int>? toSet = ref CollectionsMarshal.GetValueRefOrAddDefault(lights, from, out bool _);
        toSet ??= [];
        foreach (int id in ids.Slice(1, len - 1))
        {
            toSet.Add(id);
            ref HashSet<int>? fromSet = ref CollectionsMarshal.GetValueRefOrAddDefault(lights, id, out bool _);
            fromSet ??= [];
            fromSet.Add(from);
        }
    }

    Span<int> corners = stackalloc int[4];
    i = 0;
    foreach ((int id, _) in lights.Where(x => x.Value.Count == 2))
    {
        corners[i] = id;
        i++;
    }

    int firstCorner = corners[0];
    Dictionary<int, int> distance = GetDistance(firstCorner, lights);
    int oppositeCorner = -1;
    int maxDistance = 0;
    foreach ((int id, int dist) in distance)
    {
        if (dist > maxDistance)
        {
            oppositeCorner = id;
            maxDistance = dist;
        }
    }

    HashSet<int> diag = [];
    foreach ((int id, int dist) in distance)
    {
        if (maxDistance / 2 == dist)
        {
            diag.Add(id);
        }
    }

    int thirdCorner = corners[1] == oppositeCorner
        ? corners[2]
        : corners[1];
    distance = GetDistance(thirdCorner, lights);

    int middle = -1;
    foreach ((int id, int dist) in distance)
    {
        if (maxDistance / 2 == dist)
        {
            if (!diag.Add(id))
            {
                middle = id;
                break;
            }
        }
    }

    //Console.WriteLine(string.Join(Environment.NewLine, distance.Select(d => $"[{d.Key}]: {string.Join(',', d.Value)}")));
    //Console.WriteLine((firstCorner, oppositeCorner, thirdCorner));
    Console.WriteLine(middle);
}
void part2()
{
    Regex pattern = new(@"\d+");
    Span<int> ids = stackalloc int[16];
    Dictionary<int, HashSet<int>> adjacency = [];
    int i = 0;
    foreach (ReadOnlySpan<char> line in input)
    {
        i = 0;
        foreach (var match in pattern.EnumerateMatches(line))
        {
            ids[i] = int.Parse(line.Slice(match.Index, match.Length));
            i++;
        }

        int len = i;
        int from = ids[0];
        ref HashSet<int>? toSet = ref CollectionsMarshal.GetValueRefOrAddDefault(adjacency, from, out bool _);
        toSet ??= [];
        foreach (int id in ids.Slice(1, len - 1))
        {
            toSet.Add(id);
            ref HashSet<int>? fromSet = ref CollectionsMarshal.GetValueRefOrAddDefault(adjacency, id, out bool _);
            fromSet ??= [];
            fromSet.Add(from);
        }
    }

    int targetId = 2026;
    //int targetId = 7;
    Point[] beacons = [new(30, 47), new(59, 29), new(35, 56)];
    //Point[] beacons = [new(20, 11), new(22, 10), new(20, 12)];
    Dictionary<int, int> distance = GetDistance(start: targetId, adjacency);
    HashSet<Point>? candidates = null;
    HashSet<Point> all = [];

    for (i = 0; i < beacons.Length; i++)
    {
        Point b = beacons[i];
        int id = i + 1;
        int dist = distance[id];
        int x = b.col - dist;
        int y = b.row;
        HashSet<Point> onRadius = [];
        onRadius.Add(new(x, y));
        foreach ((int dx, int dy) in new[] { (1, 1), (1, -1), (-1, -1), (-1, 1) })
        {
            for (int j = 0; j < dist; j++)
            {
                x = x + dx;
                y = y + dy;
                onRadius.Add(new(x, y));
            }
        }

        //PrintOn2DGrid(50, 50, onRadius, Console.Out);
        all.UnionWith(onRadius);
        if (candidates is null)
        {
            candidates = [.. onRadius];
        }
        else
        {
            candidates.IntersectWith(onRadius);
        }

        //Console.WriteLine((new{onRadius.Count, dist, b}).ToString() + string.Join(';', onRadius));
        //PrintOn2DGrid(50, 50, onRadius, Console.Out);
    }

    PrintOn2DGrid(100, 100, all, Console.Out);
    Console.WriteLine(string.Join(string.Empty, candidates));
    //Console.WriteLine(string.Join(Environment.NewLine, distance.Select(d => $"[{d.Key}]: {string.Join(',', d.Value)}")));
}

static Dictionary<int, int> GetDistance(int start, Dictionary<int, HashSet<int>> adjacency)
{
    Queue<int> bfs = [];
    Dictionary<int, int> distance = [];
    bfs.Enqueue(start);
    int level = 0;
    while (bfs.Count > 0)
    {
        int count = bfs.Count;
        for (int i = 0; i < count; i++)
        {
            int id = bfs.Dequeue();
            if (distance.ContainsKey(id))
            {
                continue;
            }

            distance[id] = level;
            foreach (int child in adjacency[id])
            {
                if (child == id)
                {
                    continue;
                }

                if (!distance.ContainsKey(child))
                {
                    bfs.Enqueue(child);
                }
            }
        }

        level++;
    }

    return distance;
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
