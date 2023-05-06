using UniversityClassLibrary.DynamicArray;
using UniversityClassLibrary.HashCodes;

namespace UniversityClassLibrary.NamedArray;

public sealed class NamedArray<T> : DynamicArray<T>, IComparable<NamedArray<T>> where T : IComparable<T>, new()
{
    public string Name { get; private set; } = string.Empty;
    
    public NamedArray() { }
    
    public NamedArray(string? name, int capacity = 0) : base(capacity)
    {
        UpdateName(name);
    }
    
    public NamedArray(NamedArray<T>? namedArray) : base(namedArray)
    {
        if (namedArray is null)
        {
            return;
        }
        
        UpdateName(namedArray.Name);
    }

    public void UpdateName(string? newName)
    {
        Name = newName ?? string.Empty;
    }

    #region OverloadedOperators
    public static bool operator ==(NamedArray<T> left, NamedArray<T> right) => left.Equals(right);

    public static bool operator !=(NamedArray<T> left, NamedArray<T> right) => !(left == right);

    public static bool operator <(NamedArray<T> left, NamedArray<T> right) => left.CompareTo(right) < 0;

    public static bool operator >(NamedArray<T> left, NamedArray<T> right) => left.CompareTo(right) > 0;

    public static bool operator <=(NamedArray<T> left, NamedArray<T> right) => left.CompareTo(right) <= 0;

    public static bool operator >=(NamedArray<T> left, NamedArray<T> right) => left.CompareTo(right) >= 0;
    #endregion

    public override bool Equals(object? obj) => obj is NamedArray<T> other && Equals(other);
    
    public bool Equals(NamedArray<T>? other) => CompareTo(other) == 0;

    public int CompareTo(NamedArray<T>? other) =>
        other is null ? 1 : string.Compare(Name, other.Name, StringComparison.Ordinal);

    // ReSharper disable once NonReadonlyMemberInGetHashCode
    public override int GetHashCode() => HashFnv.GetHashForString(Name);

    public override string ToString() =>
        $"Named array name: {Name}, count: {Count}, " +
        $"capacity: {Capacity}, reserve step: {ReserveStep}";

    public override object Clone() => new NamedArray<T>(this);
}
