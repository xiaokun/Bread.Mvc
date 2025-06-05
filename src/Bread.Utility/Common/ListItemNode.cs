namespace Bread.Utility;

public class ListItemNode<T>
{
    public string Title { get; set; } = string.Empty;

    public T? Value { get; set; } = default(T);

    public ListItemNode() { }

    public ListItemNode(string title, T value)
    {
        Title = title;
        Value = value;
    }

    public override string ToString()
    {
        return Title;
    }
}


