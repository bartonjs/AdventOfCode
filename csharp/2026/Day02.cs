using AdventOfCode.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace AdventOfCode2026
{
    public class Day02
    {
        internal static IEnumerable<int> Load()
        {
            foreach (string s in Data.Enumerate())
            {
                foreach (char c in s)
                {
                    yield return c switch
                    {
                        'r' => 1,
                        'o' => 2,
                        'y' => 3,
                        'g' => 4,
                        'b' => 5,
                        'v' => 6,
                        _ => throw new Exception(),
                    };
                }
            }
        }

        internal static void Problem1()
        {
            long ret = 0;
            var data = Load();
            int pos = 1;

            foreach (int nextPos in data)
            {
                if (nextPos == pos)
                {
                    ret += 6;
                }
                else if (nextPos > pos)
                {
                    ret += (nextPos - pos);
                }
                else
                {
                    ret += 6 - pos;
                    ret += nextPos;
                }

                pos = nextPos;
            }

            Console.WriteLine(ret);
        }

        internal static void Problem2()
        {
            long ret = 0;
            List<int> data = Load().ToList();
            int pos = 1;

#if !LAME
            Dictionary<int, int> dict = new();

            foreach (int nextPos in data)
            {
                ref int count = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, nextPos, out _);
                count++;
            }

            long next = 6 * dict[1];
            ret += next;

            for (int i = 6; i > 1; i--)
            {
                if (dict.TryGetValue(i, out int count))
                {
                    ret += ((long)count - 1) * 6;

                    if (i > pos)
                    {
                        ret += i - pos;
                    }
                    else
                    {
                        ret += 6 - pos + i;
                    }    

                    pos = i;
                }
            }
#else
            IEnumerable<int> ordered = data.Where(static x => x == 1).Concat(data.Where(static x => x != 1).OrderByDescending(static x => x));

            foreach (int nextPos in ordered)
            {
                if (nextPos == pos)
                {
                    ret += 6;
                }
                else if (nextPos > pos)
                {
                    ret += (nextPos - pos);
                }
                else
                {
                    ret += 6 - pos;
                    ret += nextPos;
                }

                pos = nextPos;
            }
#endif

            Console.WriteLine(ret);
        }
    }
}
