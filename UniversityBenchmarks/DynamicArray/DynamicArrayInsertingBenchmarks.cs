using BenchmarkDotNet.Attributes;

namespace University.Benchmarks.DynamicArray;

public class DynamicArrayInsertingBenchmarks : DynamicArrayBenchmarksBase
{
    [BenchmarkCategory("Insert")]
    [Benchmark(Baseline = true)]
    public void ListInsert()
    {
        List.Insert(Count / 2, NewItem);
        List.RemoveAt(Count);
    }

    [BenchmarkCategory("Insert")]
    [Benchmark]
    public void ArrayListInsert()
    {
        ArrayList.Insert(Count / 2, NewItem);
        ArrayList.RemoveAt(Count);
    }

    [BenchmarkCategory("Insert")]
    [Benchmark]
    public void DynamicArrayInsert()
    {
        DynamicArray.Insert(Count / 2, NewItem);
        DynamicArray.RemoveAt(Count);
    }

    [BenchmarkCategory("AddToBegin")]
    [Benchmark(Baseline = true)]
    public void ListAddToBegin()
    {
        List.Insert(0, NewItem);
        List.RemoveAt(Count);
    }

    [BenchmarkCategory("AddToBegin")]
    [Benchmark]
    public void ArrayListAddToBegin()
    {
        ArrayList.Insert(0, NewItem);
        ArrayList.RemoveAt(Count);
    }

    [BenchmarkCategory("AddToBegin")]
    [Benchmark]
    public void DynamicArrayAddToBegin()
    {
        DynamicArray.AddToBegin(NewItem);
        DynamicArray.RemoveAt(Count);
    }
}