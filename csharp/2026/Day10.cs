using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AdventOfCode.Util;

namespace AdventOfCode2026
{
    public class Day10
    {
        private static readonly Directions2D[] s_allDirections = new[] {Directions2D.North, Directions2D.East, Directions2D.South, Directions2D.West};

        internal static IEnumerable<DynamicPlane<char>> Load()
        {
            DynamicPlane<char> plane = null;

            foreach (string s in Data.Enumerate())
            {
                if (string.IsNullOrEmpty(s))
                {
                    yield return plane;
                    plane = null;
                    continue;
                }

                plane ??= new DynamicPlane<char>(s.Length);
                plane.PushY(s.ToCharArray());
            }

            yield return plane;
        }

        internal static void Problem1()
        {
            long ret = 1;
            List<Point> robots = new();
            List<Point> shelters = new();

            foreach (DynamicPlane<char> plane in Load())
            {
                robots.Clear();
                shelters.Clear();

                foreach (Point p in plane.AllPoints())
                {
                    char value = plane[p];

                    if (value == '@')
                    {
                        robots.Add(p);
                    }
                    else if (value == 'S')
                    {
                        shelters.Add(p);
                    }
                }

                IEnumerator<Point> orderedRobots = robots.OrderBy(p => p.X).ThenBy(p => p.Y).GetEnumerator();
                IEnumerator<Point> orderedShelters = shelters.OrderBy(p => p.X).ThenBy(p => p.Y).GetEnumerator();

                long planeScore = 0;

                while (orderedRobots.MoveNext())
                {
                    orderedShelters.MoveNext();

                    long pathScore = SimpleAStar(plane, orderedRobots.Current, orderedShelters.Current);

                    planeScore += pathScore;
                }

                ret *= planeScore;
            }

            Console.WriteLine(ret);
        }

        private static int SimpleAStar(DynamicPlane<char> world, Point from, Point to)
        {
            return Pathing.AStar(
                world,
                from,
                to,
                Neighbors,
                static (candidate, end, world) => candidate.ManhattanDistance(end));

            static IEnumerable<(Point Neighbor, int Cost)> Neighbors(Point from, DynamicPlane<char> world)
            {
                foreach (Point candidate in from.GetCardinalNeighbors())
                {
                    if (world[candidate] != '#')
                    {
                        yield return (candidate, 1);
                    }
                }
            }
        }

        private struct PointSet : IEquatable<PointSet>
        {
            internal int Count { get; }

            private InlineArray12<Point> _points;

            internal PointSet(int count)
            {
                Count = count;
            }

            internal PointSet(List<Point> points)
            {
                for (int i = 0; i < points.Count; i++)
                {
                    _points[i] = points[i];
                }

                Count = points.Count;
            }

            internal Point this[int index]
            {
                get => _points[index];
                set => _points[index] = value;
            }

            internal PointSet Clone()
            {
                PointSet ret = new(Count);

                for (int i = 0; i < Count; i++)
                {
                    ret._points[i] = _points[i];
                }

                return ret;
            }

            public bool Equals(PointSet other)
            {
                if (Count != other.Count)
                {
                    return false;
                }
                for (int i = 0; i < Count; i++)
                {
                    if (_points[i] != other._points[i])
                    {
                        return false;
                    }
                }
                return true;
            }

            public override bool Equals(object obj)
            {
                return obj is PointSet other && Equals(other);
            }

            public override int GetHashCode()
            {
                HashCode hc = new();

                for (int i = 0; i < Count; i++)
                {
                    hc.Add(_points[i]);
                }

                return hc.ToHashCode();
            }
        }

        internal static void Problem2()
        {
            long ret = 1;
            List<Point> robots = new();
            List<Point> shelters = new();

            foreach (DynamicPlane<char> plane in Load())
            {
                robots.Clear();
                shelters.Clear();

                foreach (Point p in plane.AllPoints())
                {
                    char value = plane[p];

                    if (value == '@')
                    {
                        robots.Add(p);
                    }
                    else if (value == 'S')
                    {
                        shelters.Add(p);
                    }
                }

                List<Point> orderedRobots = robots.OrderBy(p => p.X).ThenBy(p => p.Y).ToList();
                List<Point> orderedShelters = shelters.OrderBy(p => p.X).ThenBy(p => p.Y).ToList();

                // Precompute, for each shelter, the shortest distance from every
                // reachable cell to that shelter.
                //
                // Takes advantage of the fact that no point can reach two shelters.

                Dictionary<Point, int> shelterDistances = new();

                for (int i = 0; i < orderedShelters.Count; i++)
                {
                    Dictionary<Point, int> localDistances = Pathing.DijkstraCosts(
                        plane,
                        orderedShelters[i],
                        static (p, world) =>
                        {
                            List<(Point, int)> ret = new();

                            foreach (Point candidate in p.GetCardinalNeighbors())
                            {
                                if (world[candidate] != '#')
                                {
                                    ret.Add((candidate, 1));
                                }
                            }

                            return ret;
                        });

                    foreach (var kvp in localDistances)
                    {
                        shelterDistances.Add(kvp.Key, kvp.Value);
                    }
                }

                long pathScore = Pathing.AStar(
                    (Plane: plane, Distances: shelterDistances),
                    new PointSet(orderedRobots),
                    new PointSet(orderedShelters),
                    Neighbors,
                    static (candidate, end, world) =>
                    {
                        int minCost = 0;

                        for (int i = 0; i < candidate.Count; i++)
                        {
                            int thisSolve = world.Distances[candidate[i]];

                            minCost = int.Max(minCost, thisSolve);
                        }

                        return minCost;
                    });

                Console.WriteLine($"Finished part with pathLen {pathScore}");

                ret *= pathScore;
            }

            static IEnumerable<(PointSet Neighbor, int Cost)> Neighbors(
                PointSet from,
                (DynamicPlane<char> Plane, Dictionary<Point, int> Distances) world)
            {
                PointSet next = from.Clone();

                foreach (Directions2D direction in s_allDirections)
                {
                    bool anyMoved = false;

                    for (int i = 0; i < next.Count; i++)
                    {
                        Point moved = next[i].GetNeighbor(direction);

                        if (world.Plane[moved] != '#')
                        {
                            next[i] = moved;
                            anyMoved = true;
                        }
                    }

                    if (anyMoved)
                    {
                        yield return (next, 1);
                        next = from.Clone();
                    }
                }
            }

            Console.WriteLine(ret);
        }
    }
}
