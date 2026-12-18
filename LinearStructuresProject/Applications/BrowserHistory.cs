using LinearStructuresProject.Dynamic;

namespace LinearStructuresProject.Applications;

public sealed class BrowserHistory
{
    private readonly DynamicStack<string> _back = new();
    private readonly DynamicStack<string> _forward = new();
    private string? _current;
    public string? Current => _current;
    public int StoredPageCount => _back.Count + _forward.Count + (_current is null ? 0 : 1);
    public string[] BackPages => _back.ToArray();
    public string[] ForwardPages => _forward.ToArray();
    public void Visit(string address) { if (string.IsNullOrWhiteSpace(address)) throw new ArgumentException("Escribe una dirección o nombre de página.", nameof(address)); if (_current is not null) _back.Push(_current); _current = address.Trim(); _forward.Clear(); }
    public bool Back() { if (_back.IsEmpty()) return false; _forward.Push(_current!); _current = _back.Pop(); return true; }
    public bool Forward() { if (_forward.IsEmpty()) return false; _back.Push(_current!); _current = _forward.Pop(); return true; }
    public void Clear() { _back.Clear(); _forward.Clear(); _current = null; }
}
