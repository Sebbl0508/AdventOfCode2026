namespace AdventOfCode.Common;

public class Grid<T> {
    public T[] Data { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }

    public Grid(int width, int height) {
        Width = width;
        Height = height;

        Data = new T[Width * Height];
    }

    public void Set(int x, int y, T data) {
        Data[y * Width + x] = data;
    }

    public T Get(int x, int y) {
        return Data[y * Width + x];
    }

    public static Grid<char> FromString(string input) {
        var lines = input.Split(Environment.NewLine);
        if (lines is null || lines.Length == 0) {
            throw new Exception("Invalid input");
        }

        var width = lines.First().Length;
        var height = lines.Length;

        var grid = new Grid<char>(width, height);

        foreach (var (y, line) in lines.Index()) {
            if (line.Length != width) {
                throw new Exception("Invalid input: different line lengths");
            }

            foreach (var (x, chr) in line.Index()) {
                grid.Set(x, y, chr);
            }
        }

        return grid;
    }
}