namespace LinearStructuresProject.Native;

public static class NativeCollectionsDemo
{
    public static string Run()
    {
        var stack = new Stack<string>(); stack.Push("A"); stack.Push("B");
        var queue = new Queue<string>(); queue.Enqueue("A"); queue.Enqueue("B");
        var list = new LinkedList<string>(); list.AddLast("A"); list.AddLast("B");
        return $"Stack<T> pop={stack.Pop()}; Queue<T> dequeue={queue.Dequeue()}; LinkedList<T> count={list.Count}";
    }
}
