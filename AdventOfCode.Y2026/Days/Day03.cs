using AdventOfCode.Common;

namespace AdventOfCode.Y2026.Days;

public class Day03(string inputPath) : AdventOfCodeDay(inputPath) {
    private record Rect(int X1, int Y1, int X2, int Y2);

    private const char TREE = '#';
    private const char GROUND = '.';

    public override void Part01() {
        var grid = Grid<char>.FromString(InputString);

        var numRects = 0;

        for (var y = 0; y < grid.Height; y++) {
            for (var x = 0; x < grid.Width; x++) {
                var c = grid.Get(x, y);

                if (c == TREE) {
                    var rects = SearchForRect(grid, x, y, true);
                    numRects += rects.Length;
                }
            }
        }

        Log($"[Day01] Got {numRects} squares");
    }

    public override void Part02() {
        // TODO
    }

    private Rect[] SearchForRect(Grid<char> grid, int x, int y, bool onlySquare) {
        var distRight = new List<int>();
        var distDown = new List<int>();

        // Search for trees to the right and remember their distance
        for (int xx = x+1; xx < grid.Width; xx++) {
            if (grid.Get(xx, y) == TREE) {
                var dist = xx - x;
                distRight.Add(dist);
            }
        }

        for (int yy = y+1; yy < grid.Height; yy++) {
            if (grid.Get(x, yy) == TREE) {
                var dist = yy - y;
                distDown.Add(dist);
            }
        }

        var rects = new List<Rect>();

        foreach (var dr in distRight) {
            foreach (var dd in distDown) {
                if (onlySquare) {
                    if (dr != dd) {
                        continue;
                    }
                }

                var xx = x + dr;
                var yy = y + dd;

                if (grid.Get(xx, yy) == TREE) {
                    rects.Add(new Rect(x, y, xx, yy));
                }
            }
        }

        return rects.ToArray();
    }
}