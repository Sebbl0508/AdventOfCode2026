using AdventOfCode.Common;

namespace AdventOfCode.Y2026.Days;

public class Day03(string inputPath) : AdventOfCodeDay(inputPath) {
    private record Rect(int X1, int Y1, int X2, int Y2);
    private record Vec2i(int X, int Y);
    private record RRect(Vec2i P1, Vec2i P2, Vec2i P3, Vec2i P4);

    private const char TREE = '#';
    private const char GROUND = '.';

    public override void Part01() {
        var grid = Grid<char>.FromString(InputString);

        var numRects = 0;

        for (var y = 0; y < grid.Height; y++) {
            for (var x = 0; x < grid.Width; x++) {
                var c = grid.Get(x, y);

                if (c == TREE) {
                    var rects = SearchForRect(grid, x, y);
                    numRects += rects.Length;
                }
            }
        }

        Log($"[Part01] Got {numRects} squares");
    }

    public override void Part02() {
        var grid = Grid<char>.FromString(InputString);
        var trees = CollectTrees(grid);

        var squares = new List<RRect>();

        foreach (var tree in trees) {
            var newSquares = SearchForSquareWithRotation(grid, trees, tree);
            squares.AddRange(newSquares);
        }

        // Since i don't deduplicate rectangles, just divide by 4..
        // (This is so dumb)
        Log($"[Part02] Got {squares.Count / 4} squares");
    }

    private Rect[] SearchForRect(Grid<char> grid, int x, int y) {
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
                if (dr != dd) {
                    continue;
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

    private bool CompareSquare(Vec2i[] s1, Vec2i[] s2) {
        foreach (var p1 in s1) {
            var contains = false;

            foreach (var p2 in s2) {
                if (p1 == p2) {
                    contains = true;
                    break;
                }
            }

            if (!contains) {
                return false;
            }
        }

        return true;
    }

    private Vec2i[] CollectTrees(Grid<char> grid) {
        var trees = new List<Vec2i>();

        for (var y = 0; y < grid.Height; y++) {
            for (var x = 0; x < grid.Width; x++) {
                if (grid.Get(x, y) == TREE) {
                    trees.Add(new Vec2i(x, y));
                }
            }
        }

        return trees.ToArray();
    }

    private RRect[] SearchForSquareWithRotation(Grid<char> grid, Vec2i[] trees, Vec2i pos) {
        var squares = new List<Vec2i[]>();

        foreach (var tree in trees.Where(it => it != pos)) {
            var vec1 = new Vec2i(tree.X - pos.X, tree.Y - pos.Y);
            var vec2 = new Vec2i(vec1.Y * -1, vec1.X);

            var p1 = pos;
            var p2 = tree;
            var p3 = new Vec2i(pos.X + vec2.X, pos.Y + vec2.Y);
            var p4 = new Vec2i(p3.X + vec1.X, p3.Y + vec1.Y);

            Vec2i[] positions = [p1, p2, p3, p4];

            var valid = true;

            foreach (var p in positions) {
                if (p.X >= grid.Width || p.Y >= grid.Height || p.X < 0 || p.Y < 0) {
                    valid = false;
                    break;
                }

                if (grid.Get(p.X, p.Y) != TREE) {
                    valid = false;
                    break;
                }
            }

            if (valid) {
                squares.Add(positions);
            }
        }

        return squares
            .Select(s => new RRect(s[0], s[1], s[2], s[3]))
            .ToArray();
    }
}