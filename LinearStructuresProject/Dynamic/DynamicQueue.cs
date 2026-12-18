using LinearStructuresProject.Models;

namespace LinearStructuresProject.Dynamic;

public sealed class DynamicQueue<T>
{
    private Node<T>? _front;
    private Node<T>? _rear;
    public int Count { get; private set; }
    public bool IsEmpty() => _front is null;
    public void Enqueue(T value) { var node = new Node<T>(value); if (_rear is null) _front = _rear = node; else { _rear.Next = node; _rear = node; } Count++; }
    public T Dequeue() { if (_front is null) throw new InvalidOperationException("La cola está vacía."); T value = _front.Value; _front = _front.Next; Count--; if (_front is null) _rear = null; return value; }
    public T Peek() => _front is null ? throw new InvalidOperationException("La cola está vacía.") : _front.Value;
    public T[] ToArray() { var result = new T[Count]; int i = 0; for (var current = _front; current is not null; current = current.Next) result[i++] = current.Value; return result; }
    public string Show() => IsEmpty() ? "[vacía]" : $"Frente -> {string.Join(" -> ", ToArray())} -> Final";
}
