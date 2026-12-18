namespace LinearStructuresProject.Static;

public sealed class StaticQueue<T>
{
    private readonly T?[] _items;
    private int _front;
    private int _rear = -1;
    public StaticQueue(int capacity) { if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity)); _items = new T[capacity]; }
    public int Count => _rear < _front ? 0 : _rear - _front + 1;
    public int Capacity => _items.Length;
    public bool IsEmpty() => Count == 0;
    public bool IsFull() => _rear == _items.Length - 1;
    public void Enqueue(T value) { if (IsFull()) throw new InvalidOperationException("La cola simple está llena; el arreglo no reutiliza posiciones liberadas hasta vaciarse."); _items[++_rear] = value; }
    public T Dequeue() { if (IsEmpty()) throw new InvalidOperationException("La cola está vacía."); T value = _items[_front]!; _items[_front++] = default; if (_front > _rear) { _front = 0; _rear = -1; } return value; }
    public T Peek() => IsEmpty() ? throw new InvalidOperationException("La cola está vacía.") : _items[_front]!;
    public T[] ToArray() { var result = new T[Count]; for (int i = 0; i < result.Length; i++) result[i] = _items[_front + i]!; return result; }
    public string Show() => IsEmpty() ? "[vacía]" : $"Frente -> {string.Join(" -> ", ToArray())} -> Final";
}
