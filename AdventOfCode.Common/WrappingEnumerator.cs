using System.Collections;

namespace AdventOfCode.Common;

public class WrappingEnumerable<T>(IEnumerable<T> orig) : IEnumerable<T> {
    public IEnumerator<T> GetEnumerator() {
        return new WrappingEnumerator<T>(orig);
    }

    IEnumerator IEnumerable.GetEnumerator() {
        return GetEnumerator();
    }
}

internal class WrappingEnumerator<T>(IEnumerable<T> orig) : IEnumerator<T> {
    private int i = -1;
    private readonly T[] _data = orig.ToArray();

    public T Current => _data[i];

    object IEnumerator.Current => Current;

    public void Dispose() {}

    public bool MoveNext() {
        i += 1;

        if (i >= _data.Length) {
            i = 0;
        }

        return true;
    }

    public void Reset() {
        i = -1;
    }
}