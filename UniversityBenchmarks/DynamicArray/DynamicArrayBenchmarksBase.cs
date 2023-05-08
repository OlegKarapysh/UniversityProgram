using System.Collections;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using UniversityClassLibrary.DynamicArray;

namespace University.Benchmarks.DynamicArray;

[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public abstract class DynamicArrayBenchmarksBase
{
    protected const int NewItem = -1;

    [Params(100, 10_000)]
    public int Count { get; set; }

    protected List<int> List { get; private set; } = new();
    protected ArrayList ArrayList { get; private set; } = new();
    protected DynamicArray<int> DynamicArray { get; private set; } = new();

    [GlobalSetup]
    public virtual void Setup()
    {
        var values = CreateValues();

        List = new List<int>(values);
        ArrayList = new ArrayList(values);
        DynamicArray = CreateDynamicArray(values);
    }

    protected virtual int[] CreateValues() => Enumerable.Range(0, Count).ToArray();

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