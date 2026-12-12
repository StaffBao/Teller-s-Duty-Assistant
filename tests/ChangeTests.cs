// Standalone .NET 6 console test. Compile with src/Change.cs only.
using System;
using System.Linq;

namespace TellerAssistant
{
    internal static class ChangeTests
    {
        private static int checks;

        private static void Check(bool condition, string description)
        {
            if (!condition) throw new InvalidOperationException(description);
            checks++;
        }

        private static void CheckPlan(int amount, int[] values, int? minimum)
        {
            int[] plan = Change.Plan(amount, values);
            bool correct = minimum.HasValue
                ? plan != null && plan.Length == minimum.Value &&
                  plan.Sum(n => (long)n) == amount && plan.All(n => n > 0 && values.Contains(n))
                : plan == null;
            if (!correct)
            {
                string notes = values == null ? "null" : string.Join(",", values);
                string actual = plan == null ? "null" : $"{plan.Length} notes [{string.Join(",", plan.Take(12))}]";
                throw new InvalidOperationException(
                    $"amount={amount}, drawer=[{notes}], minimum={minimum?.ToString() ?? "null"}, got {actual}");
            }
            checks++;
        }

        // Independent oracle for small amounts: try all combinations of note counts.
        private static int? BruteForce(int amount, int[] values)
        {
            int[] notes = values.Where(v => v > 0).Distinct().ToArray();
            int? best = null;
            void Enumerate(int index, int remainder, int used)
            {
                if (remainder == 0)
                {
                    if (!best.HasValue || used < best.Value) best = used;
                    return;
                }
                if (index == notes.Length) return;
                int denomination = notes[index];
                for (int count = 0; count <= remainder / denomination; count++)
                    Enumerate(index + 1, remainder - count * denomination, used + count);
            }
            Enumerate(0, amount, 0);
            return best;
        }

        public static void Main()
        {
            CheckPlan(0, Array.Empty<int>(), 0);
            CheckPlan(0, new[] { 1, 5 }, 0);
            CheckPlan(1, new[] { 1 }, 1);
            CheckPlan(1, new[] { 5 }, null);
            CheckPlan(1, Array.Empty<int>(), null);
            CheckPlan(1, null, null);
            CheckPlan(-1, new[] { 1 }, null);
            CheckPlan(int.MinValue, new[] { 1 }, null);
            CheckPlan(int.MaxValue, new[] { 1 }, null);
            CheckPlan(8, new[] { -5, 0, int.MaxValue }, null);
            CheckPlan(6, new[] { 1, 3, 4 }, 2); // 3+3 beats 4+1+1
            CheckPlan(8, new[] { 6, 4 }, 2);    // greedy would strand a remainder of 2
            CheckPlan(7, new[] { 4, 6 }, null); // not a multiple of the GCD
            CheckPlan(14, new[] { 6, 10 }, null); // GCD divides target, but no solution
            CheckPlan(7, new[] { 4, 5 }, null);
            CheckPlan(300, new[] { -5, 0, 200, 200, 150, 50, 1000 }, 2);
            CheckPlan(375, new[] { 100, 50, 20, 10, 5 }, 6);
            CheckPlan(100, new[] { 1, 5, 50 }, 2);
            CheckPlan(1_000_000, new[] { 1_000_000 }, 1);
            CheckPlan(1_000_001, new[] { 1_000_001 }, null);
            CheckPlan(10_000, new[] { 1 }, 10_000);
            CheckPlan(10_001, new[] { 1 }, null);
            CheckPlan(64, Enumerable.Range(1, 64).ToArray(), 1);
            CheckPlan(65, Enumerable.Range(1, 65).ToArray(), null);
            CheckPlan(20, Enumerable.Repeat(5, 100).ToArray(), 4);
            Check(Change.Describe(new[] { 1, 50, 5, 1, 50 }) == "50×2  5×1  1×2", "grouped summary");
            Check(Change.Describe(Array.Empty<int>()) == "", "empty summary");
            Check(Change.Delta(275, 375) == "! 少 100", "shortfall");
            Check(Change.Delta(375, 275) == "! 多 100", "overpayment");
            Check(Change.Delta(0, 0) == "+ 金额相符", "exact match");
            Check(Change.Delta(int.MaxValue, int.MinValue) == "! 多 4294967295", "large excess");
            Check(Change.Delta(int.MinValue, int.MaxValue) == "! 少 4294967295", "large deficit");

            Check(Change.Delta(100,100,true) == "+ Amount matches", "English exact");
            Check(Change.Delta(123,100,true) == "! Over 23", "English excess");
            Check(Change.Delta(79,100,true) == "! Short 21", "English deficit");
            int directed = checks;
            const int seed = 3428570;
            var random = new Random(seed);
            for (int trial = 0; trial < 256; trial++)
            {
                int[] values = Enumerable.Range(0, random.Next(1, 7)).Select(_ => random.Next(-2, 17)).ToArray();
                for (int amount = 0; amount <= 35; amount++)
                    CheckPlan(amount, values, BruteForce(amount, values));
            }
            Console.WriteLine($"PASS {checks} checks: {directed} directed, {checks - directed} exhaustive comparisons (seed {seed}).");
        }
    }
}
