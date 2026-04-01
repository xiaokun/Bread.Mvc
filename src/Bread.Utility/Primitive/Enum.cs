namespace Bread.Utility;

public interface IEnumDescriptioner<T> where T : Enum
{
    string GetDescription(T value);

    T[] GetValues();
}