using System.Collections;

internal class SwabBackArray<T> : IEnumerable<T>
{
    private readonly T[] _array;

    public T this[uint index]
    {
        get
        {
            if (index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return _array[index];
        }
    }

    public SwabBackArray(uint capacity)
    {
        _array = new T[capacity];
        Count = 0;
    }

    public uint Count { get; private set; }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < Count; i++)
            yield return _array[i];
    }

    public void RemoveAt(int index)
    {
        _array[index] = _array[Count - 1];
        Count--;
    }

    public void Add(T item)
    {
        _array[Count] = item;
        Count++;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
