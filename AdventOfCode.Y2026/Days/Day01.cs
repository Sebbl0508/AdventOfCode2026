using AdventOfCode.Common;

namespace AdventOfCode.Y2026.Days;

public class Day01(string inputPath) : AdventOfCodeDay(inputPath) {
    // Dictionary maps number=>count
    private Dictionary<int, int> _numbers = new();

    public override void Run() {
        foreach (var line in InputString.Split(Environment.NewLine)) {
            var trimmed = line.Trim();
            if (trimmed.IsWhiteSpace()) {
                continue;
            }

            var number = int.Parse(trimmed);

            _numbers.TryAdd(number, 0);
            _numbers[number] += 1;
        }

        var highest = _numbers.OrderByDescending(kv => kv.Value)
            .Take(3);
        
        var lowest = _numbers.OrderBy(kv => kv.Value)
            .Take(3);

        var result = 1;
        foreach (var n in highest) {
            Log($"{n.Key} => {n.Value}");
            result *= n.Key;
        }
        
        Log($"Part 1 Result: {result}");
        
        result = 1;
        foreach (var n in lowest) {
            Log($"{n.Key} => {n.Value}");
            result *= n.Key;
        }
        
        Log($"Part 2 Result: {result}");
    }

    public override void Part01() {
        throw new NotImplementedException();
    }

    public override void Part02() {
        throw new NotImplementedException();
    }
}