using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Util;

namespace AdventOfCode2026
{
    public class Day03
    {
        internal static DynamicPlane<bool> Load()
        {
            DynamicPlane<bool> plane = null;

            foreach (string s in Data.Enumerate())
            {
                if (plane is null)
                {
                    plane = new DynamicPlane<bool>(s.Length);
                }

                plane.PushY(s.Select(static c => c == '#').ToArray());
            }

            return plane;
        }

        internal static void Problem1()
        {
            long ret = 0;
            DynamicPlane<bool> data = Load();

            for (int y = 0; y < data.Height; y++)
            {
                for (int x = 0; x < data.Width; x++)
                {
                    Point here= new Point(x, y);
                    
                    if (!data[here])
                    {
                        continue;
                    }

                    for (int distance = data.Width - x - 1; distance > 0; distance--)
                    {
                        if (y + distance >= data.Height)
                        {
                            continue;
                        }

                        Point right = here.East(distance);
                        Point down = here.South(distance);
                        Point downRight = down.East(distance);

                        if (data[right] && data[down] && data[downRight])
                        {
                            ret++;
                        }
                    }
                }
            }

            Console.WriteLine(ret);
        }

        internal static void Problem2()
        {
            long ret = 0;
            DynamicPlane<bool> data = Load();

            for (int y = 0; y < data.Height; y++)
            {
                for (int x = 0; x < data.Width; x++)
                {
                    Point here = new Point(x, y);

                    if (!data[here])
                    {
                        continue;
                    }

                    for (int dx = 1; x + dx < data.Width; dx++)
                    {
                        for (int dy = 0; y + dy < data.Height; dy++)
                        {
                            int realDx = dx - dy;

                            Point rightish = here.East(dx).South(dy);
                            Point downish = here.South(dx).West(dy);
                            Point downishRightish = downish.East(dx).South(dy);
                            
                            if (data.TryGetValue(rightish, out bool r) && r &&
                                data.TryGetValue(downish, out bool d) && d &&
                                data.TryGetValue(downishRightish, out bool dr) && dr)
                            {
                                ret++;
                            }
                        }
                    }
                }
            }

            Console.WriteLine(ret);
        }
    }
}
