namespace UniversityClassLibrary.DynamicArray;

public interface IDynamicArray<T> : IList<T>, ICloneable, IComparable<IDynamicArray<T>>
    where T : IComparable<T>, new()
{
    int ReserveStep { get; set; }
    int DefaultReserveStep { get; }

    void Resize(int newSize);
    void Sort();
    void Sort(IComparer<T>? comparer);
    void AddToBegin(T item);
    void AddSorted(T item);
    void ReorderAt(int index);
    int IndexOfBinary(T item);
}
