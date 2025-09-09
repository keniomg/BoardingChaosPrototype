using System.Collections.Generic;
using System.Linq;

public class PriorityQueue<T>
{
    private List<(T, float)> elements = new List<(T, float)>();

    public int Count => elements.Count;

    public void Enqueue(T item, float priority)
    {
        elements.Add((item, priority));
        elements.Sort((x, y) => x.Item2.CompareTo(y.Item2));
    }

    public T Dequeue()
    {
        var item = elements[0].Item1;
        elements.RemoveAt(0);
        return item;
    }

    public bool Contains(T item)
    {
        return elements.Any(x => x.Item1.Equals(item));
    }
}
