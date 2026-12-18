using LinearStructuresProject.Applications;
using LinearStructuresProject.Dynamic;
using LinearStructuresProject.Native;
using LinearStructuresProject.Static;

namespace LinearStructuresProject;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Contains("--test", StringComparer.OrdinalIgnoreCase)) return RunTests();
        RunMenu(); return 0;
    }

    private static void RunMenu()
    {
        var history = new BrowserHistory();
        while (true)
        {
            Console.WriteLine("\nSIMULADOR Y DEMOSTRACIÓN DE ESTRUCTURAS LINEALES");
            Console.WriteLine("1. Demostrar estructuras estáticas y dinámicas");
            Console.WriteLine("2. Comparar colecciones genéricas de .NET");
            Console.WriteLine("3. Visitar página  4. Regresar  5. Avanzar");
            Console.WriteLine("6. Mostrar historial  7. Limpiar historial  0. Salir");
            Console.Write("Opción: "); string? option = Console.ReadLine();
            if (option is null) return;
            try
            {
                switch (option)
                {
                    case "1": RunStructureDemo(); break;
                    case "2": Console.WriteLine(NativeCollectionsDemo.Run()); break;
                    case "3": Console.Write("Dirección o nombre: "); history.Visit(Console.ReadLine() ?? ""); ShowHistory(history); break;
                    case "4": Console.WriteLine(history.Back() ? "Se regresó una página." : "No existen páginas anteriores."); ShowHistory(history); break;
                    case "5": Console.WriteLine(history.Forward() ? "Se avanzó una página." : "No existen páginas siguientes."); ShowHistory(history); break;
                    case "6": ShowHistory(history); break;
                    case "7": history.Clear(); Console.WriteLine("Historial limpiado."); ShowHistory(history); break;
                    case "0": return;
                    default: Console.WriteLine("Opción no válida."); break;
                }
            }
            catch (Exception exception) when (exception is ArgumentException or InvalidOperationException) { Console.WriteLine($"Error: {exception.Message}"); }
        }
    }

    private static void ShowHistory(BrowserHistory history)
    {
        Console.WriteLine($"Página actual: {history.Current ?? "(ninguna)"}");
        Console.WriteLine($"Atrás [tope primero]: {string.Join(" <- ", history.BackPages)}");
        Console.WriteLine($"Adelante [tope primero]: {string.Join(" <- ", history.ForwardPages)}");
        Console.WriteLine($"Páginas almacenadas: {history.StoredPageCount}");
    }

    private static void RunStructureDemo()
    {
        var stack = new StaticStack<int>(2); stack.Push(10); stack.Push(20);
        Console.WriteLine($"Pila: {stack.Show()}, Peek={stack.Peek()}, llena={stack.IsFull()}, Pop={stack.Pop()}");
        try { stack.Push(30); stack.Push(40); } catch (InvalidOperationException exception) { Console.WriteLine($"Desbordamiento controlado: {exception.Message}"); }
        var queue = new StaticQueue<int>(3); queue.Enqueue(1); queue.Enqueue(2); queue.Enqueue(3); queue.Dequeue();
        Console.WriteLine($"Cola simple tras quitar 1: {queue.Show()}; no reutiliza la posición inicial hasta vaciarse.");
        var circular = new CircularQueue<int>(3); circular.Enqueue(1); circular.Enqueue(2); circular.Enqueue(3); circular.Dequeue(); circular.Enqueue(4);
        Console.WriteLine($"Cola circular reutiliza espacio: {circular.Show()}");
        var list = new DynamicLinkedList<string>(); list.InsertLast("B"); list.InsertFirst("A"); list.InsertAt(2, "C"); list.Remove("B");
        Console.WriteLine($"Lista enlazada: {list.Show()}, cantidad={list.Count}");
        var dynamicStack = new DynamicStack<int>(); dynamicStack.Push(7); dynamicStack.Push(8);
        var dynamicQueue = new DynamicQueue<int>(); dynamicQueue.Enqueue(7); dynamicQueue.Enqueue(8);
        Console.WriteLine($"Pila dinámica: {dynamicStack.Show()}, pop={dynamicStack.Pop()}; cola dinámica: {dynamicQueue.Show()}, dequeue={dynamicQueue.Dequeue()}");
        var emptyQueue = new StaticQueue<int>(2);
        try { emptyQueue.Dequeue(); } catch (InvalidOperationException exception) { Console.WriteLine($"Eliminación en cola vacía controlada: {exception.Message}"); }
    }

    private static int RunTests()
    {
        int passed = 0;
        void Check(string name, Action test) { test(); passed++; Console.WriteLine($"PASS: {name}"); }
        Check("Pila estática, LIFO, Peek, llena y vacía", () => { var s = new StaticStack<int>(2); Assert(s.IsEmpty()); s.Push(1); s.Push(2); Assert(s.IsFull() && s.Peek() == 2 && s.Pop() == 2 && s.Pop() == 1 && s.IsEmpty()); Throws(() => s.Pop()); Throws(() => s.Peek()); });
        Check("Desbordamiento de pila", () => { var s = new StaticStack<int>(1); s.Push(1); Throws(() => s.Push(2)); });
        Check("Cola simple FIFO y capacidad sin reutilización anticipada", () => { var q = new StaticQueue<int>(2); q.Enqueue(1); q.Enqueue(2); Assert(q.Dequeue() == 1); Throws(() => q.Enqueue(3)); Assert(q.Dequeue() == 2); q.Enqueue(3); Assert(q.Peek() == 3); });
        Check("Cola circular reutiliza posiciones", () => { var q = new CircularQueue<int>(3); q.Enqueue(1); q.Enqueue(2); q.Enqueue(3); Assert(q.Dequeue() == 1); q.Enqueue(4); Assert(q.ToArray().SequenceEqual(new[] { 2, 3, 4 })); Throws(() => q.Enqueue(5)); });
        Check("Lista enlazada: todas las operaciones", () => { var l = new DynamicLinkedList<int>(); l.InsertFirst(2); l.InsertLast(4); l.InsertAt(1, 3); Assert(l.ToArray().SequenceEqual(new[] { 2, 3, 4 }) && l.GetAt(1) == 3 && l.Contains(4)); Assert(l.Remove(3) && l.RemoveFirst() == 2 && l.RemoveLast() == 4 && l.IsEmpty()); ThrowsArgument(() => l.GetAt(0)); });
        Check("Pila dinámica", () => { var s = new DynamicStack<int>(); s.Push(1); s.Push(2); Assert(s.Peek() == 2 && s.Pop() == 2 && s.Pop() == 1 && s.IsEmpty()); Throws(() => s.Pop()); });
        Check("Cola dinámica y rear al borrar último", () => { var q = new DynamicQueue<int>(); q.Enqueue(1); Assert(q.Dequeue() == 1 && q.IsEmpty()); q.Enqueue(2); q.Enqueue(3); Assert(q.Peek() == 2 && q.Dequeue() == 2 && q.Dequeue() == 3); Throws(() => q.Dequeue()); });
        Check("Comparación nativa permitida", () => Assert(NativeCollectionsDemo.Run().Contains("pop=B") && NativeCollectionsDemo.Run().Contains("dequeue=A")));
        Check("Historial básico, back y forward", () => { var h = new BrowserHistory(); h.Visit("A"); h.Visit("B"); h.Visit("C"); Assert(h.Back() && h.Current == "B" && h.Forward() && h.Current == "C"); });
        Check("Nueva visita limpia ForwardStack", () => { var h = new BrowserHistory(); h.Visit("A"); h.Visit("B"); h.Back(); h.Visit("X"); Assert(h.Current == "X" && h.ForwardPages.Length == 0 && !h.Forward()); });
        Check("Limpiar e intentar volver", () => { var h = new BrowserHistory(); h.Visit("A"); h.Clear(); Assert(h.StoredPageCount == 0 && !h.Back() && h.Current is null); });
        Check("Navegación múltiple conserva orden", () => { var h = new BrowserHistory(); foreach (var p in new[] { "A", "B", "C", "D" }) h.Visit(p); Assert(h.Back() && h.Back() && h.Current == "B" && h.Forward() && h.Forward() && h.Current == "D"); });
        Console.WriteLine($"\nPruebas aprobadas: {passed}/12"); return 0;
    }

    private static void Assert(bool condition) { if (!condition) throw new InvalidOperationException("Falló una aserción."); }
    private static void Throws(Action action) { try { action(); } catch (InvalidOperationException) { return; } throw new InvalidOperationException("Se esperaba InvalidOperationException."); }
    private static void ThrowsArgument(Action action) { try { action(); } catch (ArgumentOutOfRangeException) { return; } throw new InvalidOperationException("Se esperaba ArgumentOutOfRangeException."); }
}
