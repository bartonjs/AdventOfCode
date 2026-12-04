using System;
using System.Collections.Generic;
using AdventOfCode.Util;

namespace AdventOfCode2026
{
    public class Day04
    {
        internal static readonly char[] s_alphabet = "roygbv".ToCharArray();

        internal static IEnumerable<string> Load()
        {
            return Data.Enumerate();
        }

        internal static void Problem1()
        {
            long ret = 0;
            var data = Load();
            List<char> instructions = new();

            foreach (string s in Load())
            {
                ret += RunBetter(s);
            }

            Console.WriteLine(ret);
        }

        // Problem 1, original (slow) solution
        internal static void Problem3()
        {
            long ret = 0;
            var data = Load();
            List<char> instructions = new();

            foreach (string s in Load())
            {
                if (s.IndexOfAnyExcept('?') < 0)
                {
                    ret++;
                    continue;
                }

                ret += RunBfs(s);
            }

            Console.WriteLine(ret);
        }

        internal static void Problem2()
        {
            string target = "";

            foreach (string s in Load())
            {
                target += s.Trim();
            }

            for (int i = 1; i <= target.Length; i++)
            {
                if (CheckLen(target, i))
                {
                    Console.WriteLine(i);
                    return;
                }
            }

            throw new Exception();
        }

        internal static int RunBetter(string s)
        {
            for (int i = 1; i <= s.Length; i++)
            {
                if (CheckLen(s, i))
                {
                    return i;
                }
            }

            throw new Exception();
        }

        internal static bool CheckLen(string s, int len)
        {
            ReadOnlySpan<char> check = s.AsSpan(0, len);
            char[] instructions = null;

            for (int i = 0; i < s.Length; i++)
            {
                char real = s[i];
                char instr = check[i % len];

                if (real == instr || real == '?')
                {
                    continue;
                }

                // Lock the wildcard.
                if (instr == '?')
                {
                    if (instructions is null)
                    {
                        instructions = check.ToArray();
                        check = instructions;
                    }

                    instructions[i % len] = real;
                }
                else
                {
                    return false;
                }
            }

            Utils.TraceForSample(check);
            return true;
        }


        private static int RunBfs(string s)
        {
            (bool found, string value) = Pathing.BreadthFirstSearch(
                s,
                "",
                cur => Mismatch(s, cur) == -1,
                Next,
                true);

            if (!found)
            {
                throw new Exception();
            }

            Utils.TraceForSample($"{s} => {value.Length} ({value})");
            return value.Length;

            static IEnumerable<string> Next(string cur, string s)
            {
                int mismatch = Mismatch(s, cur);

                if (mismatch < cur.Length)
                {
                    yield break;
                }

                if (cur.Length == 0)
                {
                    if (s[0] != '?')
                    {
                        yield return "" + s[0];
                        yield break;
                    }
                }
                else if (mismatch == cur.Length)
                {
                    char next = s[mismatch];
                    yield return cur + next;
                    yield break;
                }

                foreach (char c in s_alphabet)
                {
                    yield return cur + c;
                }
            }
        }

        private static int Mismatch(string s, string instructions)
        {
            if (instructions.Length == 0)
            {
                return 0;
            }

            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != '?' && s[i] != instructions[i % instructions.Length])
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
