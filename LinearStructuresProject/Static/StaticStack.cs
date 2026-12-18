namespace LinearStructuresProject.Static;

public sealed class StaticStack<T>
{
    private readonly T?[] _items;
    private int _top = -1;
    public StaticStack(int capacity) { if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity)); _items = new T[capacity]; }
    public int Count => _top + 1;
    public int Capacity => _items.Length;
    public bool IsEmpty() => _top == -1;
    public bool IsFull() => _top == _items.Length - 1;
    public void Push(T value) { if (IsFull()) throw new InvalidOperationException("La pila está llena."); _items[++_top] = value; }
    public T Pop() { if (IsEmpty()) throw new InvalidOperationException("La pila está vacía."); T value = _items[_top]!; _items[_top--] = default; return value; }
    public T Peek() => IsEmpty() ? throw new InvalidOperationException("La pila está vacía.") : _items[_top]!;
    public void Clear() { while (!IsEmpty()) _items[_top--] = default; }
    public T[] ToArray() { var result = new T[Count]; for (int i = 0; i < Count; i++) result[i] = _items[i]!; return result; }
    public string Show() { var result = new System.Text.StringBuilder("Tope -> "); for (int i = _top; i >= 0; i--) result.Append(_items[i]).Append(i == 0 ? "" : " -> "); return IsEmpty() ? "[vacía]" : result.ToString(); }
}
