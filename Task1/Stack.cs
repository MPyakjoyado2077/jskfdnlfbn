public class Stack<T>
{
    List<T>_list= new List<T>()
    {};
    public void Push(T item)
    {
        _list.Add(item);
    }
    public void Pop(T item)
    {
     _list.Remove(item);
    
    }
public void Peek()
    {
        
    }
}