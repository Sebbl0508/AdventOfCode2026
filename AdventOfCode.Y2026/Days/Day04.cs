using System.Text;
using AdventOfCode.Common;

namespace AdventOfCode.Y2026.Days;

public class Day04(string inputPath) : AdventOfCodeDay(inputPath) {
    private static readonly char[] PATTERN = "roygbv".ToCharArray();

    public override void Part01() {
        foreach (var line in InputString.Split(Environment.NewLine)) {
            var origColors = line.ToCharArray();
            var existingParts = line.Split('?').Where(it => !string.IsNullOrWhiteSpace(it)).ToArray();
        }
    }

    public override void Part02() {
        // TODO
    }

    private string Print(string instructions, int length) {
        var e = new WrappingEnumerable<char>(instructions);

        var sb = new StringBuilder();
        sb.Append(e.Take(length));

        return sb.ToString();
    }
}