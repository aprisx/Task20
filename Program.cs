using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // пример графа
        int n = 5;
        List<int>[] graph = new List<int>[n];
        for (int i = 0; i < n; i++) graph[i] = new List<int>();

        graph[0].Add(1);
        graph[1].Add(2);
        graph[2].Add(0);
        graph[1].Add(3);
        graph[3].Add(4);

        Console.WriteLine("Косарайю:");
        Kosaraju(graph);

        Console.WriteLine("\nШарниры:");
        FindArticulationPoints(graph);

        Console.WriteLine("\nМакс поток:");
        EdmondsKarp();
    }

    // ---------------- Косарайю ----------------
    static void Kosaraju(List<int>[] g)
    {
        int n = g.Length;
        bool[] used = new bool[n];
        Stack<int> order = new Stack<int>();

        void dfs1(int v)
        {
            used[v] = true;
            foreach (var to in g[v])
                if (!used[to]) dfs1(to);
            order.Push(v);
        }

        for (int i = 0; i < n; i++)
            if (!used[i]) dfs1(i);

        // транспонирование
        List<int>[] gt = new List<int>[n];
        for (int i = 0; i < n; i++) gt[i] = new List<int>();
        for (int v = 0; v < n; v++)
            foreach (var to in g[v])
                gt[to].Add(v);

        for (int i = 0; i < used.Length; i++) used[i] = false;

        void dfs2(int v)
        {
            used[v] = true;
            Console.Write(v + " ");
            foreach (var to in gt[v])
                if (!used[to]) dfs2(to);
        }

        while (order.Count > 0)
        {
            int v = order.Pop();
            if (!used[v])
            {
                dfs2(v);
                Console.WriteLine();
            }
        }
    }

    // ---------------- Шарниры ----------------
    static void FindArticulationPoints(List<int>[] g)
    {
        int n = g.Length;
        int[] tin = new int[n], low = new int[n];
        bool[] used = new bool[n];
        int timer = 0;

        void dfs(int v, int p = -1)
        {
            used[v] = true;
            tin[v] = low[v] = timer++;
            int children = 0;

            foreach (var to in g[v])
            {
                if (to == p) continue;
                if (used[to])
                    low[v] = Math.Min(low[v], tin[to]);
                else
                {
                    dfs(to, v);
                    low[v] = Math.Min(low[v], low[to]);
                    if (low[to] >= tin[v] && p != -1)
                        Console.WriteLine(v);
                    children++;
                }
            }

            if (p == -1 && children > 1)
                Console.WriteLine(v);
        }

        for (int i = 0; i < n; i++)
            if (!used[i]) dfs(i);
    }

    // ---------------- Эдмондс-Карп ----------------
    static void EdmondsKarp()
    {
        int[,] cap = {
            {0, 3, 2, 0},
            {0, 0, 5, 2},
            {0, 0, 0, 3},
            {0, 0, 0, 0}
        };

        int n = cap.GetLength(0);
        int s = 0, t = 3;
        int flow = 0;

        while (true)
        {
            int[] parent = new int[n];
            for (int i = 0; i < parent.Length; i++) parent[i] = -1; Queue<int> q = new Queue<int>();
            q.Enqueue(s);
            parent[s] = s;

            while (q.Count > 0 && parent[t] == -1)
            {
                int v = q.Dequeue();
                for (int to = 0; to < n; to++)
                {
                    if (parent[to] == -1 && cap[v, to] > 0)
                    {
                        parent[to] = v;
                        q.Enqueue(to);
                    }
                }
            }

            if (parent[t] == -1) break;

            int add = int.MaxValue;
            for (int v = t; v != s; v = parent[v])
                add = Math.Min(add, cap[parent[v], v]);

            for (int v = t; v != s; v = parent[v])
            {
                cap[parent[v], v] -= add;
                cap[v, parent[v]] += add;
            }

            flow += add;
        }

        Console.WriteLine(flow);
    }
}