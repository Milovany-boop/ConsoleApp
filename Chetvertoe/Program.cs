using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var size = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int m = size[0], n = size[1];
        var maze = new int[m, n];
        for (int i = 0; i < m; i++)
        {
            var row = Console.ReadLine().Split().Select(int.Parse).ToArray();
            for (int j = 0; j < n; j++) maze[i, j] = row[j];
        }
        var start = Console.ReadLine().Split().Select(int.Parse).ToArray();
        var end = Console.ReadLine().Split().Select(int.Parse).ToArray();

        var queue = new Queue<(int x, int y)>();
        var parents = new Dictionary<(int, int), (int, int)>();
        queue.Enqueue((start[0], start[1]));
        parents[(start[0], start[1])] = (-1, -1);
        int[] dx = { -1, 1, 0, 0 }, dy = { 0, 0, -1, 1 };
        bool found = false;

        while (queue.Count > 0)
        {
            var curr = queue.Dequeue();
            if (curr.x == end[0] && curr.y == end[1]) { found = true; break; }
            for (int i = 0; i < 4; i++)
            {
                int nx = curr.x + dx[i], ny = curr.y + dy[i];
                if (nx >= 0 && nx < m && ny >= 0 && ny < n && maze[nx, ny] == 0 && !parents.ContainsKey((nx, ny)))
                {
                    queue.Enqueue((nx, ny));
                    parents[(nx, ny)] = curr;
                }
            }
        }

        if (!found) Console.WriteLine("None");
        else
        {
            var path = new List<string>();
            var curr = (end[0], end[1]);
            while (curr != (-1, -1))
            {
                path.Add($"({curr.Item1},{curr.Item2})");
                curr = parents[curr];
            }
            path.Reverse();
            Console.WriteLine(string.Join("\n", path));
        }
    }
}