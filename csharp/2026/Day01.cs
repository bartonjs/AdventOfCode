using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using AdventOfCode.Util;

namespace AdventOfCode2026
{
    public class Day01
    {
        internal static Dictionary<long, long> Load()
        {
            Dictionary<long, long> dict = new();

            foreach (string s in Data.Enumerate())
            {
                long key = long.Parse(s);
                ref long value = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, key, out _);
                value++;
            }

            return dict;
        }

        internal static void Problem1()
        {
            long ret = 1;
            Dictionary<long, long> dict = Load();

            foreach (var kvp in dict.OrderByDescending(static kvp => kvp.Value).Take(3))
            {
                ret *= kvp.Key;
            }

            Console.WriteLine(ret);
        }

        internal static void Problem2()
        {
            long ret = 1;
            Dictionary<long, long> dict = Load();
            
            foreach (var kvp in dict.OrderBy(static kvp => kvp.Value).Take(3))
            {
                ret *= kvp.Key;
            }

            Console.WriteLine(ret);
        }
    }
}
