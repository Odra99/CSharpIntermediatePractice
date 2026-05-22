namespace C_IntermediatePractice;

public class Stack
{
    private List<object> _elements;

    public Stack()
    {
        _elements = new List<object>();
    }

    public void Push(object obj)
    {
       if(obj == null)
        {
            throw new InvalidOperationException("Cannot push null item.");
        }
        _elements.Add(obj);
    }

    public object Pop()
    {
        if(_elements.Count == 0)
        {
            throw new InvalidOperationException("Stack is empty. Cannot pop item.");
        }
        var top = _elements.Count-1;
        var result = _elements[top];
        _elements.RemoveAt(top);
        return result;
    }

    public void Clear()
    {
        _elements.Clear();
    }
}