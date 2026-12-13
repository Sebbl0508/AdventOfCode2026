using System.Reflection;
using AdventOfCode.Common;

internal class Program {
    enum RunMode {
        Normal,
        Example,
    }
    
    public static void Main(string[] args) {
        RunAll();
    }

    private static void RunAll(RunMode runMode = RunMode.Normal) {
        var classes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.IsSubclassOf(typeof(AdventOfCodeDay)))
            .OrderBy(it => it.Name, StringComparer.Ordinal)
            .ToList();

        foreach (var cls in classes) {
            var name = cls.Name;
            var fileName = runMode == RunMode.Normal ? $"{name}.txt" : $"{name}.example.txt";
            var input = Path.Combine("Inputs", "2026", fileName);

            try {
                var inst = Activator.CreateInstance(cls, input) as AdventOfCodeDay;

                if (inst is null) {
                    Console.WriteLine($"[{name}] Can't create instance.");
                    continue;
                }

                inst.Run();
            } catch (Exception e) {
                Console.WriteLine($"[{name}] Error running:\n{e}");
            }
        }
    }
}