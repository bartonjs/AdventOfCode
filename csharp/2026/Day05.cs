using System;
using System.Collections.Generic;
using System.Diagnostics;
using AdventOfCode.Util;

namespace AdventOfCode2026
{
    public class Day05
    {
        internal static List<Button> Load()
        {
            List<Button> buttons = new();

            foreach (string s in Data.Enumerate())
            {
                ReadOnlySpan<char> cdr = s;

                while (Button.TryParse(cdr, out Button button, out int charsConsumed))
                {
                    buttons.Add(button);
                    cdr = cdr.Slice(charsConsumed);
                }
            }

            return buttons;
        }

        internal static void Problem1()
        {
            long ret = 0;
            HashSet<long> values = new();
            List<Button> buttons = Load();

            values.Add(0);

            static IEnumerable<(int, long)> Next((int Count, long Value) cur, (List<Button> Buttons, HashSet<long> Values) world)
            {
                if (cur.Count < 3)
                {
                    int nextDepth = cur.Count + 1;

                    foreach (Button b in world.Buttons)
                    {
                        long value = b.Press(cur.Value);

                        if (world.Values.Add(value))
                        {
                            yield return (nextDepth, value);
                        }
                    }
                }
            }

            Pathing.BreadthFirstSearch(
                (buttons, values),
                (Count: 0, Value: 0L),
                cur => false,
                Next,
                childrenDoNotRepeat: true);

            foreach (long val in values)
            {
                Utils.TraceForSample(val.ToString());
                ret += val;
            }

            Console.WriteLine(ret);
        }

        internal static void Problem2()
        {
            long ret = 0;
            HashSet<long> values = new();
            List<Button> buttons = Load();

            values.Add(0);

            static IEnumerable<long> Next(long cur, (List<Button> Buttons, HashSet<long> Values) world)
            {
                foreach (Button b in world.Buttons)
                {
                    long value = b.Press(cur);

                    if (value < 10000 && world.Values.Add(value))
                    {
                        yield return value;
                    }
                }
            }

            Pathing.BreadthFirstSearch(
                (buttons, values),
                0L,
                cur => false,
                Next,
                childrenDoNotRepeat: true);

            foreach (long val in values)
            {
                ret += val;
            }

            Console.WriteLine(ret);
        }

        internal sealed class Button
        {
            private Func<long, string> _func;
            private Func<long, long> _numFunc;

            public string Label { get; }

            private Button(string label, Func<long, string> func)
            {
                Label = label;
                _func = func;
            }

            private Button(string label, Func<long, long> func)
            {
                Label = label;
                _numFunc = func;
            }

            private static Button ForText(string label, Func<long, string> func)
                => new Button(label, func);

            private static Button ForNumbers(string label, Func<long, long> func)
                => new Button(label, func);

            private static Button Append(char c) =>
                ForText($"[{c}]", cur => cur == 0 ? c.ToString() : cur.ToString() + c);

            private static Button Replace(char a, char b) =>
                ForText($"[{a}->{b}]", cur => cur.ToString().Replace(a, b));

            private static Button Multiply(int val) =>
                ForNumbers($"[*{val}]", cur => cur * val);

            private static Button Divide(int val) =>
                ForNumbers($"[/{val}]", cur => cur / val);

            private static Button Octal() =>
                ForText("[oct]", cur => Convert.ToString(cur, 8));

            private static Button Backspace() =>
                ForText("[bksp]", cur => cur < 10 ? "0" : cur.ToString()[0..^1]);

            public long Press(long cur)
            {
                if (_numFunc is not null)
                {
                    return _numFunc(cur);
                }

                return long.Parse(_func(cur));
            }

            public static bool TryParse(ReadOnlySpan<char> input, out Button button, out int charsConsumed)
            {
                int start = input.IndexOf('[');

                if (start < 0)
                {
                    button = null;
                    charsConsumed = 0;
                    return false;
                }

                start++;

                int end = input.IndexOf("]");
                char firstChar = input[start];

                if (end == start + 1)
                {
                    button = Append(firstChar);
                }
                else if (firstChar == '*')
                {
                    int value = int.Parse(input.Slice(start + 1, end - start - 1));
                    button = Multiply(value);
                }
                else if (firstChar == '/')
                {
                    int value = int.Parse(input.Slice(start + 1, end - start - 1));
                    button = Divide(value);
                }
                else if (firstChar == 'b')
                {
                    Debug.Assert(input.Slice(start).StartsWith("bksp]"));
                    button = Backspace();
                }
                else if (firstChar == 'o')
                {
                    Debug.Assert(input.Slice(start).StartsWith("oct]"));
                    button = Octal();
                }
                else if (char.IsDigit(firstChar))
                {
                    Debug.Assert(input[start + 1] == '-');
                    Debug.Assert(input[start + 2] == '>');

                    button = Replace(firstChar, input[start + 3]);
                }
                else
                {
                    throw new Exception();
                }

                charsConsumed = end + 1;
                return true;
            }
        }
    }
}
