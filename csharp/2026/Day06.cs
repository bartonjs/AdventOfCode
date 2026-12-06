using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using AdventOfCode.Util;

namespace AdventOfCode2026
{
    public class Day06
    {
        internal static Dictionary<int, HashSet<int>> Load()
        {
            Dictionary<int, HashSet<int>> ret = new();

            foreach (string s in Data.Enumerate())
            {
                int dash = s.IndexOf('-');
                int a = int.Parse(s.AsSpan(0, dash));
                ReadOnlySpan<char> cdr = s.AsSpan(dash + 1);

                ref HashSet<int> set = ref CollectionsMarshal.GetValueRefOrAddDefault(ret, a, out bool exists);

                if (!exists)
                {
                    set = new();
                }

                foreach (Range range in cdr.Split(','))
                {
                    int friend = int.Parse(cdr[range]);
                    set.Add(friend);

                    ref HashSet<int> friendSet =
                        ref CollectionsMarshal.GetValueRefOrAddDefault(ret, friend, out exists);

                    if (!exists)
                    {
                        friendSet = new();
                    }

                    friendSet.Add(a);
                }
            }

            return ret;
        }

        internal static void Problem1()
        {
            Dictionary<int, HashSet<int>> data = Load();
            Dictionary<int, int> distances = new();

            HashSet<int> corners = new(data.Where(kvp => kvp.Value.Count == 2).Select(kvp => kvp.Key));
            data[-1] = corners;

            Pathing.BreadthFirstSearch(
                (Data: data, Distances: distances),
                (Distance: -1, Node: -1),
                static cur => false,
                MoveNext,
                childrenDoNotRepeat: true);

            static IEnumerable<(int Distance, int Node)> MoveNext(
                (int Distance, int Node) cur,
                (Dictionary<int, HashSet<int>> Data, Dictionary<int, int> Distances) state)
            {
                foreach (int friend in state.Data[cur.Node])
                {
                    int nextDistance = cur.Distance + 1;

                    if (state.Distances.TryAdd(friend, nextDistance))
                    {
                        yield return (nextDistance, friend);
                    }
                }
            }

            Console.WriteLine(distances.MaxBy(static kvp => kvp.Value).Key);
        }

        internal static void Problem2()
        {
            Dictionary<int, HashSet<int>> data = Load();
            //Dictionary<int, Point> locations = new();

            int gridSize = (int)Math.Sqrt(data.Count);
            Debug.Assert(gridSize * gridSize == data.Count);
            int corner = data.First(kvp => kvp.Value.Count == 2).Key;

            Point here = new Point(0, 0);
            FixedPlane<int> plane = new(gridSize, gridSize);
            //locations[corner] = here;
            plane[here] = corner;

            int cur = corner;
            int next = data[corner].First();

            Point one = default;
            Point two = default;
            Point three = default;
            Point target = default;

            Assign(cur, here, ref one, ref two, ref three, ref target);

            static void Assign(int cur, Point here, ref Point one, ref Point two, ref Point three, ref Point target)
            {
                if (cur == 1)
                {
                    one = here;
                }
                else if (cur == 2)
                {
                    two = here;
                }
                else if (cur == 3)
                {
                    three = here;
                }
                else if (cur == 2026)
                {
                    target = here;
                }
            }

            for (int i = 1; i < gridSize; i++)
            {
                data[cur].Remove(next);
                data[next].Remove(cur);
                here = here.East();
                plane[here] = next;

                Assign(cur, here, ref one, ref two, ref three, ref target);
                cur = next;
                next = data[cur].MinBy(idx => data[idx].Count);
            }

            for (int row = 1; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {
                    here = new Point(col, row);
                    Point up = here.North();
                    int upVal = plane[up];
                    cur = data[upVal].Single();
                    plane[here] = cur;
                    Assign(cur, here, ref one, ref two, ref three, ref target);

                    data[upVal].Remove(cur);
                    data[cur].Remove(upVal);

                    if (col > 0)
                    {
                        Point left = here.West();
                        int leftVal = plane[left];
                        data[cur].Remove(leftVal);
                        data[leftVal].Remove(cur);
                    }
                }
            }

            Point oneActual = new(47, 30);
            Point twoActual = new(29, 59);
            Point threeActual = new(56, 35);

            int dx12Actual = twoActual.X - oneActual.X;
            int dy12Actual = twoActual.Y - oneActual.Y;
            int dx12 = two.X - one.X;
            int dy12 = two.Y - one.Y;

            Console.WriteLine($"One: {one} (vs {oneActual})");
            Console.WriteLine($"Two: {two} (vs {twoActual})");
            Console.WriteLine($"Three: {three} (vs {threeActual})");
            Console.WriteLine($"Target: {target}");

            // Are the X and Y axes correctly oriented?
            if (Math.Abs(dx12) == Math.Abs(dx12Actual))
            {
                if (dx12 == dx12Actual)
                {
                    Console.WriteLine("X+");
                }
                else
                {
                    Console.WriteLine("X-");
                    one = new Point(gridSize - one.X, one.Y);
                    two = new Point(gridSize - two.X, two.Y);
                    target = new Point(gridSize - target.X, target.Y);
                }

                if (dy12 == dy12Actual)
                {
                    Console.WriteLine("Y+");
                }
                else
                {
                    Console.WriteLine("Y-");
                    one = new Point(one.X, gridSize - one.Y);
                    two = new Point(two.X, gridSize - two.Y);
                    target = new Point(target.X, gridSize - target.Y);
                }
            }
            else
            {
                Console.WriteLine("Axes swapped");
                one = new Point(one.Y, one.X);
                two = new Point(two.Y, two.X);
                target = new Point(target.Y, target.X);

                if (dx12 == dy12Actual)
                {
                    Console.WriteLine("X+");
                }
                else
                {
                    Console.WriteLine("X-");
                    one = new Point(one.X, gridSize - one.Y);
                    two = new Point(two.X, gridSize - two.Y);
                    target = new Point(target.X, gridSize - target.Y);
                }

                if (dy12 == dx12Actual)
                {
                    Console.WriteLine("Y+");
                }
                else
                {
                    Console.WriteLine("Y-");
                    one = new Point(gridSize - one.X, one.Y);
                    two = new Point(gridSize - two.X, two.Y);
                    target = new Point(gridSize - target.X, target.Y);
                }
            }

            Console.WriteLine($"Corrected one: {one} vs {oneActual}: ({oneActual.X - one.X}, {oneActual.Y - one.Y}))");
            Console.WriteLine($"Corrected two: {two} vs {twoActual}: ({twoActual.X - two.X}, {twoActual.Y - two.Y})");
            Console.WriteLine($"Corrected target: {target}");

            Point targetActual = new Point(oneActual.X + (target.X - one.X), oneActual.Y + (target.Y - one.Y));
            Console.WriteLine(targetActual);
        }
    }
}
