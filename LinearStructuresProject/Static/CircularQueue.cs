namespace LinearStructuresProject.Static;

public sealed class CircularQueue<T>
{
    private readonly T?[] _items;
    private int _front;
    private int _count;
    public CircularQueue(int capacity) { if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity)); _items = new T[capacity]; }
    public int Count => _count;
    public int Capacity => _items.Length;
    public bool IsEmpty() => _count == 0;
    public bool IsFull() => _count == _items.Length;
    public void Enqueue(T value) { if (IsFull()) throw new InvalidOperationException("La cola circular está llena."); _items[(_front + _count) % _items.Length] = value; _count++; }
    public T Dequeue() { if (IsEmpty()) throw new InvalidOperationException("La cola circular está vacía."); T value = _items[_front]!; _items[_front] = default; _front = (_front + 1) % _items.Length; _count--; return value; }
    public T Peek() => IsEmpty() ? throw new InvalidOperationException("La cola circular está vacía.") : _items[_front]!;
    public T[] ToArray() { var result = new T[_count]; for (int i = 0; i < _count; i++) result[i] = _items[(_front + i) % _items.Length]!; return result; }
    public string Show() => IsEmpty() ? "[vacía]" : $"Frente -> {string.Join(" -> ", ToArray())} -> Final (circular)";
}
