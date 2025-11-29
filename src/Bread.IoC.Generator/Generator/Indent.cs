namespace Bread.IoC.Generator;

internal class Indent
{
    private string _indent = string.Empty;
    private int _size;

    public Indent(int size = 4)
    {
        _size = size;
    }

    public void Push()
    {
        _indent += new string(' ', _size);
    }

    public void Pop()
    {
        if (_indent.Length >= _size) {
            _indent = _indent.Substring(0, _indent.Length - _size);
        }
    }

    public override string ToString()
    {
        return _indent;
    }
}
