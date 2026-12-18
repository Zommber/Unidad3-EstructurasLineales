using LinearStructuresProject.Models;

namespace LinearStructuresProject.Dynamic;

public sealed class DynamicStack<T>
{
    private Node<T>? _top;
    public int Count { get; private set; }
    public bool IsEmpty() => _top is null;
    public void Push(T value) { _top = new Node<T>(value) { Next = _top }; Count++; }
    public T Pop() { if (_top is null) throw new InvalidOperationException("La pila está vacía."); T value = _top.Value; _top = _top.Next; Count--; return value; }
    public T Peek() => _top is null ? throw new InvalidOperationException("La pila está vacía.") : _top.Value;
    public void Clear() { while (!IsEmpty()) Pop(); }
    public T[] ToArray() { var result = new T[Count]; int i = 0; for (var current = _top; current is not null; current = current.Next) result[i++] = current.Value; return result; }
    public string Show() => IsEmpty() ? "[vacía]" : $"Tope -> {string.Join(" -> ", ToArray())} -> Fondo";
}
