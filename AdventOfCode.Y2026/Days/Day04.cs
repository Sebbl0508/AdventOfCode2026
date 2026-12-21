using System.Text;
using AdventOfCode.Common;

namespace AdventOfCode.Y2026.Days;

public class Day04(string inputPath) : AdventOfCodeDay(inputPath) {
    private static readonly char[] PATTERN = "roygbv".ToCharArray();

    public override void Part01() {
        foreach (var line in InputString.Split(Environment.NewLine)) {
            var origColors = line.ToCharArray();
            var existingParts = line.Split('?').Where(it => !string.IsNullOrWhiteSpace(it)).ToArray();

            var instructions = "ovyvo";

            var res = CheckBarcode(line, instructions);
            Log($"\"{line}\" with instructions \"{instructions}\" == {res}");
        }
    }

    public override void Part02() {
        // TODO
    }

    // Returns true if the instruction results in a correct reconstruction of the barcode
    private bool CheckBarcode(string input, string instructions) {
        var printedBarcode = Print(instructions, input.Length);

        foreach (var (idx, inputChar) in input.Index()) {
            var printedChar = printedBarcode[idx];

            // Input is not '?' and is not equal to the printed char
            if (inputChar != '?' && inputChar != printedChar) {
                return false;
            }
        }

        return true;
    }

    private string Print(string instructions, int length) {
        var e = new WrappingEnumerable<char>(instructions);

        var sb = new StringBuilder();
        sb.Append(e.Take(length).ToArray());

        return sb.ToString();
    }
}