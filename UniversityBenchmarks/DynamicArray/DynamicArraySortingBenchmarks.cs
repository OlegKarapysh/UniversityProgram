using System.Collections;
using BenchmarkDotNet.Attributes;
using UniversityClassLibrary.DynamicArray;

namespace University.Benchmarks.DynamicArray;

public class DynamicArraySortingBenchmarks : DynamicArrayBenchmarksBase
{
    private const int RandomSeed = 42;

    protected override int[] CreateValues()
    {
        var random = new Random(RandomSeed);
        return Enumerable.Range(0, Count).Select(_ => random.Next()).ToArray();
    }

    [BenchmarkCategory("Sort")]
    [Benchmark(Baseline = true)]
    public List<int> ListSort()
    {
        var list = new List<int>(List);
        list.Sort();
        return list;
    }

    [BenchmarkCategory("Sort")]
    [Benchmark]
    public ArrayList ArrayListSort()
    {
        var arrayList = (ArrayList)ArrayList.Clone();
        arrayList.Sort();
        return arrayList;
    }

    [BenchmarkCategory("Sort")]
    [Benchmark]
    public DynamicArray<int> DynamicArraySort()
    {
        var dynamicArray = new DynamicArray<int>(DynamicArray);
        dynamicArray.Sort();
        return dynamicArray;
    }
}