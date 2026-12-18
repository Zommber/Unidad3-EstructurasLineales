using LinearStructuresProject.Models;

namespace LinearStructuresProject.Dynamic;

public sealed class DynamicLinkedList<T>
{
    private Node<T>? _head;
    public int Count { get; private set; }
    public bool IsEmpty() => _head is null;
    public void InsertFirst(T value) { var node = new Node<T>(value) { Next = _head }; _head = node; Count++; }
    public void InsertLast(T value) { var node = new Node<T>(value); if (_head is null) _head = node; else { var current = _head; while (current.Next is not null) current = current.Next; current.Next = node; } Count++; }
    public void InsertAt(int index, T value) { ValidateInsertIndex(index); if (index == 0) { InsertFirst(value); return; } var previous = GetNode(index - 1); previous.Next = new Node<T>(value) { Next = previous.Next }; Count++; }
    public T RemoveFirst() { if (_head is null) throw new InvalidOperationException("La lista está vacía."); T value = _head.Value; _head = _head.Next; Count--; return value; }
    public T RemoveLast() { if (_head is null) throw new InvalidOperationException("La lista está vacía."); if (_head.Next is null) return RemoveFirst(); var current = _head; while (current.Next!.Next is not null) current = current.Next; T value = current.Next.Value; current.Next = null; Count--; return value; }
    public bool Remove(T value) { if (_head is null) return false; if (EqualityComparer<T>.Default.Equals(_head.Value, value)) { RemoveFirst(); return true; } var current = _head; while (current.Next is not null && !EqualityComparer<T>.Default.Equals(current.Next.Value, value)) current = current.Next; if (current.Next is null) return false; current.Next = current.Next.Next; Count--; return true; }
    public bool Contains(T value) { for (var current = _head; current is not null; current = current.Next) if (EqualityComparer<T>.Default.Equals(current.Value, value)) return true; return false; }
    public T GetAt(int index) => GetNode(index).Value;
    public T[] ToArray() { var result = new T[Count]; int i = 0; for (var current = _head; current is not null; current = current.Next) result[i++] = current.Value; return result; }
    public string Show() => IsEmpty() ? "[vacía]" : string.Join(" -> ", ToArray());
    private Node<T> GetNode(int index) { if (index < 0 || index >= Count) throw new ArgumentOutOfRangeException(nameof(index)); var current = _head!; for (int i = 0; i < index; i++) current = current.Next!; return current; }
    private void ValidateInsertIndex(int index) { if (index < 0 || index > Count) throw new ArgumentOutOfRangeException(nameof(index)); }
}
