using BenchmarkDotNet.Attributes;

namespace University.Benchmarks.DynamicArray;

public class DynamicArrayAccessingBenchmarks : DynamicArrayBenchmarksBase
{
    [BenchmarkCategory("GetByIndex")]
    [Benchmark(Baseline = true)]
    public long ListGetByIndex()
    {
        long sum = 0;
        for (int i = 0; i < Count; i++)
        {
            sum += List[i];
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
            sum += (int)ArrayList[i]!;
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
            sum += DynamicArray[i];
        }
        return sum;
    }

    [BenchmarkCategory("SetByIndex")]
    [Benchmark(Baseline = true)]
    public void ListSetByIndex()
    {
        for (int i = 0; i < Count; i++)
        {
            List[i] = i;
        }
    }

    [BenchmarkCategory("SetByIndex")]
    [Benchmark]
    public void ArrayListSetByIndex()
    {
        for (int i = 0; i < Count; i++)
        {
            ArrayList[i] = i;
        }
    }

    [BenchmarkCategory("SetByIndex")]
    [Benchmark]
    public void DynamicArraySetByIndex()
    {
        for (int i = 0; i < Count; i++)
        {
            DynamicArray[i] = i;
        }
    }

    [BenchmarkCategory("Enumerate")]
    [Benchmark(Baseline = true)]
    public long ListEnumerate()
    {
        long sum = 0;
        foreach (int item in List)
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
        foreach (int item in ArrayList)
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
        foreach (int item in DynamicArray)
        {
            sum += item;
        }
        return sum;
    }
}