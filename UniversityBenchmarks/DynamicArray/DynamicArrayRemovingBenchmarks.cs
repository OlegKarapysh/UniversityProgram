using BenchmarkDotNet.Attributes;

namespace University.Benchmarks.DynamicArray;

public class DynamicArrayRemovingBenchmarks : DynamicArrayBenchmarksBase
{
    [BenchmarkCategory("RemoveAt")]
    [Benchmark(Baseline = true)]
    public void ListRemoveAt()
    {
        List.RemoveAt(Count / 2);
        List.Add(NewItem);
    }

    [BenchmarkCategory("RemoveAt")]
    [Benchmark]
    public void ArrayListRemoveAt()
    {
        ArrayList.RemoveAt(Count / 2);
        ArrayList.Add(NewItem);
    }

    [BenchmarkCategory("RemoveAt")]
    [Benchmark]
    public void DynamicArrayRemoveAt()
    {
        DynamicArray.RemoveAt(Count / 2);
        DynamicArray.Add(NewItem);
    }

    [BenchmarkCategory("Remove")]
    [Benchmark(Baseline = true)]
    public void ListRemove()
    {
        var item = List[Count / 2];
        List.Remove(item);
        List.Add(item);
    }

    [BenchmarkCategory("Remove")]
    [Benchmark]
    public void ArrayListRemove()
    {
        var item = ArrayList[Count / 2];
        ArrayList.Remove(item);
        ArrayList.Add(item);
    }

    [BenchmarkCategory("Remove")]
    [Benchmark]
    public void DynamicArrayRemove()
    {
        var item = DynamicArray[Count / 2];
        DynamicArray.Remove(item);
        DynamicArray.Add(item);
    }

    [BenchmarkCategory("ClearAndRefill")]
    [Benchmark(Baseline = true)]
    public void ListClearAndRefill()
    {
        List.Clear();
        for (int i = 0; i < Count; i++)
        {
            List.Add(i);
        }
    }

    [BenchmarkCategory("ClearAndRefill")]
    [Benchmark]
    public void ArrayListClearAndRefill()
    {
        ArrayList.Clear();
        for (int i = 0; i < Count; i++)
        {
            ArrayList.Add(i);
        }
    }

    [BenchmarkCategory("ClearAndRefill")]
    [Benchmark]
    public void DynamicArrayClearAndRefill()
    {
        DynamicArray.Clear();
        for (int i = 0; i < Count; i++)
        {
            DynamicArray.Add(i);
        }
    }
}