using System;
using System.Collections.Generic;

namespace AGDL.Reference
{
    // Copy only the applicable rules. No Unity dependencies; use a game-specific adapter.
    public static class GameRules
    {
        public static float JumpSpeed(float height, float gravity)
        {
            if (!(height >= 0f) || !(gravity > 0f) || float.IsInfinity(height) || float.IsInfinity(gravity))
                throw new ArgumentOutOfRangeException();
            return (float)Math.Sqrt(2.0 * height * gravity);
        }

        public static bool TryTransfer(ref int from, ref int to, int amount)
        {
            if (from < 0 || to < 0 || amount <= 0 || from < amount || to > int.MaxValue - amount) return false;
            from -= amount;
            to += amount;
            return true; // Call on a serialized authority; aliases must not represent the same account.
        }

        public static int[] ShortestUnitPath(IReadOnlyList<int>[] graph, int start, int goal)
        {
            if (graph == null || start < 0 || goal < 0 || start >= graph.Length || goal >= graph.Length)
                throw new ArgumentOutOfRangeException();
            var parent = new int[graph.Length];
            for (int i = 0; i < parent.Length; i++) parent[i] = -1;
            var queue = new Queue<int>();
            parent[start] = start;
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                int current = queue.Dequeue();
                if (current == goal)
                {
                    var path = new List<int>();
                    for (int p = goal; ; p = parent[p]) { path.Add(p); if (p == start) break; }
                    path.Reverse();
                    return path.ToArray();
                }
                foreach (int next in graph[current])
                {
                    if (next < 0 || next >= graph.Length) throw new ArgumentException("Invalid edge");
                    if (parent[next] != -1) continue;
                    parent[next] = current;
                    queue.Enqueue(next);
                }
            }
            return Array.Empty<int>(); // No route. Search only the declared finite graph.
        }

        public static bool TryTopologicalOrder(IReadOnlyList<int>[] edges, out int[] order)
        {
            if (edges == null) throw new ArgumentNullException(nameof(edges));
            var incoming = new int[edges.Length];
            foreach (var list in edges)
                foreach (int v in list)
                {
                    if (v < 0 || v >= edges.Length) throw new ArgumentException("Invalid edge");
                    incoming[v]++;
                }
            var q = new Queue<int>();
            for (int i = 0; i < incoming.Length; i++) if (incoming[i] == 0) q.Enqueue(i);
            var result = new List<int>();
            while (q.Count > 0)
            {
                int node = q.Dequeue();
                result.Add(node);
                foreach (int v in edges[node]) if (--incoming[v] == 0) q.Enqueue(v);
            }
            if (result.Count != edges.Length) { order = Array.Empty<int>(); return false; }
            order = result.ToArray();
            return true;
        }

        public static void Shuffle<T>(IList<T> items, Random random)
        {
            if (items == null || random == null) throw new ArgumentNullException();
            for (int i = items.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                T value = items[i]; items[i] = items[j]; items[j] = value;
            }
        }

        public static int CompactColumn(int[] bottomFirst, int empty = -1)
        {
            if (bottomFirst == null) throw new ArgumentNullException(nameof(bottomFirst));
            int write = 0;
            for (int read = 0; read < bottomFirst.Length; read++)
                if (bottomFirst[read] != empty) bottomFirst[write++] = bottomFirst[read];
            int count = write;
            while (write < bottomFirst.Length) bottomFirst[write++] = empty;
            return count;
        }

        public static bool SlidingPuzzleSolvable(int[] board, int width)
        {
            // Square board; zero is blank; target is 1..N-1,0.
            if (board == null || width < 2 || (long)width * width != board.Length) throw new ArgumentException("Invalid square board");
            var seen = new bool[board.Length];
            int blank = -1;
            long inversions = 0;
            for (int i = 0; i < board.Length; i++)
            {
                int value = board[i];
                if (value < 0 || value >= board.Length || seen[value]) throw new ArgumentException("Invalid permutation");
                seen[value] = true;
                if (value == 0) { blank = i; continue; }
                for (int j = 0; j < i; j++) if (board[j] != 0 && board[j] > value) inversions++;
            }
            if (width % 2 == 1) return inversions % 2 == 0;
            int rowFromBottom = width - blank / width;
            return (inversions + rowFromBottom) % 2 == 1;
        }

        public static int TimingGrade(double offsetSeconds, double perfect, double good)
        {
            if (double.IsNaN(offsetSeconds) || double.IsInfinity(offsetSeconds) ||
                !(perfect >= 0) || !(good >= perfect) || double.IsInfinity(good)) throw new ArgumentOutOfRangeException();
            double distance = Math.Abs(offsetSeconds);
            return distance <= perfect ? 2 : distance <= good ? 1 : 0;
        }

        public static int ApplyDamage(int health, int damage)
        {
            if (health < 0 || damage < 0) throw new ArgumentOutOfRangeException();
            return damage >= health ? 0 : health - damage;
        }

        public static int NextCheckpoint(int expected, int entered, int count, out bool lapComplete)
        {
            if (count < 1 || expected < 0 || expected >= count || entered < 0 || entered >= count)
                throw new ArgumentOutOfRangeException();
            lapComplete = false;
            if (entered != expected) return expected;
            lapComplete = expected == count - 1;
            return (expected + 1) % count;
        }
    }
}
