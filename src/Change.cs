using System;
using System.Linq;
using System.Collections.Generic;

namespace TellerAssistant
{
    // Never assume a convenient currency system: choose the fewest actual drawer notes.
    internal static class Change
    {
        public static int[] Plan(int amount, IEnumerable<int> values)
        {
            if (amount < 0 || amount > 1000000 || values == null) return null;
            if (amount == 0) return Array.Empty<int>();
            var notes = values.Where(v => v > 0 && v <= amount).Distinct().OrderByDescending(x => x).ToArray();
            if (notes.Length == 0 || notes.Length > 64) return null;
            int Gcd(int x, int y) { while(y != 0) (x, y) = (y, x % y); return x; }
            int step = notes.Aggregate(Gcd);
            if (amount % step != 0) return null;
            int goal = amount / step;
            int[] count = new int[goal+1], last = new int[goal+1];
            for (int i=1; i<=goal; i++)
            {
                count[i]=goal+1;
                foreach (int note in notes)
                {
                    int d = note/step;
                    if (i >= d && count[i-d] + 1 < count[i])
                    {
                        count[i] = count[i-d] + 1;
                        last[i] = d;
                    }
                }
            }
            if (last[goal] == 0 || count[goal] > 10000) return null;
            int[] plan = new int[count[goal]];
            for (int i=0, n=goal; n>0; n-=last[n]) plan[i++]=last[n]*step;
            return plan;
        }
        public static string Describe(IEnumerable<int> plan) => string.Join("  ", plan.GroupBy(x=>x)
            .OrderByDescending(x=>x.Key).Select(x=>$"{x.Key}×{x.Count()}"));
        public static string Delta(int cash, int slip, bool english=false)
        {
            long diff = (long)cash - slip;
            if(english) return diff==0 ? "+ Amount matches" : diff<0 ? $"! Short {-diff}" : $"! Over {diff}";
            return diff == 0 ? "+ 金额相符" : diff < 0 ? $"! 少 {-diff}" : $"! 多 {diff}";
        }
    }
}
