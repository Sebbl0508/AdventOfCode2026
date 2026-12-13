namespace AdventOfCode.Common;

public abstract class AdventOfCodeDay {
    protected readonly string InputString;
    protected readonly byte[] InputBytes;
    protected readonly string ClassName;
    
    public AdventOfCodeDay(string inputPath) {
        InputString = File.ReadAllText(inputPath);
        InputBytes = File.ReadAllBytes(inputPath);

        ClassName = GetType().Name;
    }

    public virtual void Run() {
        Part01();
        Part02();
    }

    public abstract void Part01();
    public abstract void Part02();

    protected void Log(string text) {
        Console.WriteLine($"[{ClassName}] {text}");
    }
}