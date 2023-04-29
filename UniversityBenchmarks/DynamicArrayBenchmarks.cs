using System.Collections;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using UniversityClassLibrary.DynamicArray;

namespace University.Benchmarks;

[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class DynamicArrayBenchmarks
{
    private const int RandomSeed = 42;
    private const int NewItem = -1;

    [Params(100, 10_000)]
    public int Count { get; set; }

    #region Fields
    private int[] _target = Array.Empty<int>();

    private List<int> _list = new();
    private ArrayList _arrayList = new();
    private DynamicArray<int> _dynamicArray = new();

    private List<int> _unsortedList = new();
    private ArrayList _unsortedArrayList = new();
    private DynamicArray<int> _unsortedDynamicArray = new();
    #endregion

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(RandomSeed);
        var sortedValues = Enumerable.Range(0, Count).ToArray();
        var unsortedValues = Enumerable.Range(0, Count).Select(_ => random.Next()).ToArray();

        _target = new int[Count];

        _list = new List<int>(sortedValues);
        _arrayList = new ArrayList(sortedValues);
        _dynamicArray = CreateDynamicArray(sortedValues);

        _unsortedList = new List<int>(unsortedValues);
        _unsortedArrayList = new ArrayList(unsortedValues);
        _unsortedDynamicArray = CreateDynamicArray(unsortedValues);
    }

    #region Adding
    [BenchmarkCategory("Add")]
    [Benchmark(Baseline = true)]
    public List<int> ListAdd()
    {
        var list = new List<int>();
        for (int i = 0; i < Count; i++)
        {
            list.Add(i);
        }
        return list;
    }

    [BenchmarkCategory("Add")]
    [Benchmark]
    public ArrayList ArrayListAdd()
    {
        var arrayList = new ArrayList();
        for (int i = 0; i < Count; i++)
        {
            arrayList.Add(i);
        }
        return arrayList;
    }

    [BenchmarkCategory("Add")]
    [Benchmark]
    public DynamicArray<int> DynamicArrayAdd()
    {
        var dynamicArray = new DynamicArray<int>();
        for (int i = 0; i < Count; i++)
        {
            dynamicArray.Add(i);
        }
        return dynamicArray;
    }

    [BenchmarkCategory("AddWithCapacity")]
    [Benchmark(Baseline = true)]
    public List<int> ListAddWithCapacity()
    {
        var list = new List<int>(Count);
        for (int i = 0; i < Count; i++)
        {
            list.Add(i);
        }
        return list;
    }

    [BenchmarkCategory("AddWithCapacity")]
    [Benchmark]
    public ArrayList ArrayListAddWithCapacity()
    {
        var arrayList = new ArrayList(Count);
        for (int i = 0; i < Count; i++)
        {
            arrayList.Add(i);
        }
        return arrayList;
    }

    [BenchmarkCategory("AddWithCapacity")]
    [Benchmark]
    public DynamicArray<int> DynamicArrayAddWithCapacity()
    {
        var dynamicArray = new DynamicArray<int>(Count);
        for (int i = 0; i < Count; i++)
        {
            dynamicArray.Add(i);
        }
        return dynamicArray;
    }
    #endregion

    #region Inserting

    [BenchmarkCategory("Insert")]
    [Benchmark(Baseline = true)]
    public void ListInsert()
    {
        _list.Insert(Count / 2, NewItem);
        _list.RemoveAt(Count);
    }

    [BenchmarkCategory("Insert")]
    [Benchmark]
    public void ArrayListInsert()
    {
        _arrayList.Insert(Count / 2, NewItem);
        _arrayList.RemoveAt(Count);
    }

    [BenchmarkCategory("Insert")]
    [Benchmark]
    public void DynamicArrayInsert()
    {
        _dynamicArray.Insert(Count / 2, NewItem);
        _dynamicArray.RemoveAt(Count);
    }

    [BenchmarkCategory("AddToBegin")]
    [Benchmark(Baseline = true)]
    public void ListAddToBegin()
    {
        _list.Insert(0, NewItem);
        _list.RemoveAt(Count);
    }

    [BenchmarkCategory("AddToBegin")]
    [Benchmark]
    public void ArrayListAddToBegin()
    {
        _arrayList.Insert(0, NewItem);
        _arrayList.RemoveAt(Count);
    }

    [BenchmarkCategory("AddToBegin")]
    [Benchmark]
    public void DynamicArrayAddToBegin()
    {
        _dynamicArray.AddToBegin(NewItem);
        _dynamicArray.RemoveAt(Count);
    }
    #endregion

    #region Removing

    [BenchmarkCategory("RemoveAt")]
    [Benchmark(Baseline = true)]
    public void ListRemoveAt()
    {
        _list.RemoveAt(Count / 2);
        _list.Add(NewItem);
    }

    [BenchmarkCategory("RemoveAt")]
    [Benchmark]
    public void ArrayListRemoveAt()
    {
        _arrayList.RemoveAt(Count / 2);
        _arrayList.Add(NewItem);
    }

    [BenchmarkCategory("RemoveAt")]
    [Benchmark]
    public void DynamicArrayRemoveAt()
    {
        _dynamicArray.RemoveAt(Count / 2);
        _dynamicArray.Add(NewItem);
    }

    [BenchmarkCategory("Remove")]
    [Benchmark(Baseline = true)]
    public void ListRemove()
    {
        var item = _list[Count / 2];
        _list.Remove(item);
        _list.Add(item);
    }

    [BenchmarkCategory("Remove")]
    [Benchmark]
    public void ArrayListRemove()
    {
        var item = _arrayList[Count / 2];
        _arrayList.Remove(item);
        _arrayList.Add(item);
    }

    [BenchmarkCategory("Remove")]
    [Benchmark]
    public void DynamicArrayRemove()
    {
        var item = _dynamicArray[Count / 2];
        _dynamicArray.Remove(item);
        _dynamicArray.Add(item);
    }

    [BenchmarkCategory("ClearAndRefill")]
    [Benchmark(Baseline = true)]
    public void ListClearAndRefill()
    {
        _list.Clear();
        for (int i = 0; i < Count; i++)
        {
            _list.Add(i);
        }
    }

    [BenchmarkCategory("ClearAndRefill")]
    [Benchmark]
    public void ArrayListClearAndRefill()
    {
        _arrayList.Clear();
        for (int i = 0; i < Count; i++)
        {
            _arrayList.Add(i);
        }
    }

    [BenchmarkCategory("ClearAndRefill")]
    [Benchmark]
    public void DynamicArrayClearAndRefill()
    {
        _dynamicArray.Clear();
        for (int i = 0; i < Count; i++)
        {
            _dynamicArray.Add(i);
        }
    }
    #endregion

    #region Accessing
    [BenchmarkCategory("GetByIndex")]
    [Benchmark(Baseline = true)]
    public long ListGetByIndex()
    {
        long sum = 0;
        for (int i = 0; i < Count; i++)
        {
            sum += _list[i];
        }
        return sum;
    }

    [BenchmarkCategory("GetByIndex")]
    [Benchmark]
    public long ArrayListGetByIndex()
    {
        long sum = 0;
        for (int i = 0; i < Count; i++)
        {
            sum += (int)_arrayList[i]!;
        }
        return sum;
    }

    [BenchmarkCategory("GetByIndex")]
    [Benchmark]
    public long DynamicArrayGetByIndex()
    {
        long sum = 0;
        for (int i = 0; i < Count; i++)
        {
            sum += _dynamicArray[i];
        }
        return sum;
    }

    [BenchmarkCategory("SetByIndex")]
    [Benchmark(Baseline = true)]
    public void ListSetByIndex()
    {
        for (int i = 0; i < Count; i++)
        {
            _list[i] = i;
        }
    }

    [BenchmarkCategory("SetByIndex")]
    [Benchmark]
    public void ArrayListSetByIndex()
    {
        for (int i = 0; i < Count; i++)
        {
            _arrayList[i] = i;
        }
    }

    [BenchmarkCategory("SetByIndex")]
    [Benchmark]
    public void DynamicArraySetByIndex()
    {
        for (int i = 0; i < Count; i++)
        {
            _dynamicArray[i] = i;
        }
    }

    [BenchmarkCategory("Enumerate")]
    [Benchmark(Baseline = true)]
    public long ListEnumerate()
    {
        long sum = 0;
        foreach (int item in _list)
        {
            sum += item;
        }
        return sum;
    }

    [BenchmarkCategory("Enumerate")]
    [Benchmark]
    public long ArrayListEnumerate()
    {
        long sum = 0;
        foreach (int item in _arrayList)
        {
            sum += item;
        }
        return sum;
    }

    [BenchmarkCategory("Enumerate")]
    [Benchmark]
    public long DynamicArrayEnumerate()
    {
        long sum = 0;
        foreach (int item in _dynamicArray)
        {
            sum += item;
        }
        return sum;
    }
    #endregion

    #region Searching

    [BenchmarkCategory("IndexOf")]
    [Benchmark(Baseline = true)]
    public int ListIndexOf() => _list.IndexOf(Count - 1);

    [BenchmarkCategory("IndexOf")]
    [Benchmark]
    public int ArrayListIndexOf() => _arrayList.IndexOf(Count - 1);

    [BenchmarkCategory("IndexOf")]
    [Benchmark]
    public int DynamicArrayIndexOf() => _dynamicArray.IndexOf(Count - 1);

    [BenchmarkCategory("Contains")]
    [Benchmark(Baseline = true)]
    public bool ListContains() => _list.Contains(Count);

    [BenchmarkCategory("Contains")]
    [Benchmark]
    public bool ArrayListContains() => _arrayList.Contains(Count);

    [BenchmarkCategory("Contains")]
    [Benchmark]
    public bool DynamicArrayContains() => _dynamicArray.Contains(Count);

    [BenchmarkCategory("BinarySearch")]
    [Benchmark(Baseline = true)]
    public int ListBinarySearch() => _list.BinarySearch(Count - 1);

    [BenchmarkCategory("BinarySearch")]
    [Benchmark]
    public int ArrayListBinarySearch() => _arrayList.BinarySearch(Count - 1);

    [BenchmarkCategory("BinarySearch")]
    [Benchmark]
    public int DynamicArrayBinarySearch() => _dynamicArray.IndexOfBinary(Count - 1);
    #endregion

    #region Sorting

    [BenchmarkCategory("Sort")]
    [Benchmark(Baseline = true)]
    public List<int> ListSort()
    {
        var list = new List<int>(_unsortedList);
        list.Sort();
        return list;
    }

    [BenchmarkCategory("Sort")]
    [Benchmark]
    public ArrayList ArrayListSort()
    {
        var arrayList = (ArrayList)_unsortedArrayList.Clone();
        arrayList.Sort();
        return arrayList;
    }

    [BenchmarkCategory("Sort")]
    [Benchmark]
    public DynamicArray<int> DynamicArraySort()
    {
        var dynamicArray = new DynamicArray<int>(_unsortedDynamicArray);
        dynamicArray.Sort();
        return dynamicArray;
    }
    #endregion

    #region Copying
    [BenchmarkCategory("CopyTo")]
    [Benchmark(Baseline = true)]
    public void ListCopyTo() => _list.CopyTo(_target, 0);

    [BenchmarkCategory("CopyTo")]
    [Benchmark]
    public void ArrayListCopyTo() => _arrayList.CopyTo(_target, 0);

    [BenchmarkCategory("CopyTo")]
    [Benchmark]
    public void DynamicArrayCopyTo() => _dynamicArray.CopyTo(_target, 0);

    [BenchmarkCategory("Clone")]
    [Benchmark(Baseline = true)]
    public object ListClone() => new List<int>(_list);

    [BenchmarkCategory("Clone")]
    [Benchmark]
    public object ArrayListClone() => _arrayList.Clone();

    [BenchmarkCategory("Clone")]
    [Benchmark]
    public object DynamicArrayClone() => _dynamicArray.Clone();
    #endregion

    private static DynamicArray<int> CreateDynamicArray(int[] values)
    {
        var dynamicArray = new DynamicArray<int>();
        for (int i = 0; i < values.Length; i++)
        {
            dynamicArray.Add(values[i]);
        }
        return dynamicArray;
    }
}