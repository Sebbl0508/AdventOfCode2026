using System.Reflection;
using AdventOfCode.Common;

namespace AdventOfCode.Y2026;

internal static class Program {
    private enum RunMode {
        Normal,
        Example,
    }
    
    public static void Main(string[] args) {
        RunLast(RunMode.Example);
    }

    private static void RunAll(RunMode runMode = RunMode.Normal) {
        var classes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.IsSubclassOf(typeof(AdventOfCodeDay)))
            .OrderBy(it => it.Name, StringComparer.Ordinal)
            .ToList();

        foreach (var cls in classes) {
            RunDay(cls, runMode);
        }
    }

    private static void RunLast(RunMode runMode = RunMode.Normal) {
        var classes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.IsSubclassOf(typeof(AdventOfCodeDay)))
            .OrderByDescending(it => it.Name, StringComparer.Ordinal)
            .First();

        RunDay(classes, runMode);
    }

    private static void RunDay(Type day, RunMode runMode = RunMode.Normal) {
        var name = day.Name;
        var fileName = runMode == RunMode.Normal ? $"{name}.txt" : $"{name}.example.txt";
        var input = Path.Combine("Inputs", "2026", fileName);

        try {
            if (Activator.CreateInstance(day, input) is not AdventOfCodeDay inst) {
                Console.WriteLine($"[{name}] Can't create instance.");
                return;
            }

            inst.Run();
        } catch (Exception e) {
            Console.WriteLine($"[{name}] Error running:\n{e}");
        }
    }
}