using System.Collections;
using BenchmarkDotNet.Attributes;
using UniversityClassLibrary.DynamicArray;

namespace University.Benchmarks.DynamicArray;

public class DynamicArrayAddingBenchmarks : DynamicArrayBenchmarksBase
{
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
}