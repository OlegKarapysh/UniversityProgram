using BenchmarkDotNet.Attributes;

namespace University.Benchmarks.DynamicArray;

public class DynamicArraySearchingBenchmarks : DynamicArrayBenchmarksBase
{
    [BenchmarkCategory("IndexOf")]
    [Benchmark(Baseline = true)]
    public int ListIndexOf() => List.IndexOf(Count - 1);

    [BenchmarkCategory("IndexOf")]
    [Benchmark]
    public int ArrayListIndexOf() => ArrayList.IndexOf(Count - 1);

    [BenchmarkCategory("IndexOf")]
    [Benchmark]
    public int DynamicArrayIndexOf() => DynamicArray.IndexOf(Count - 1);

    [BenchmarkCategory("Contains")]
    [Benchmark(Baseline = true)]
    public bool ListContains() => List.Contains(Count);

    [BenchmarkCategory("Contains")]
    [Benchmark]
    public bool ArrayListContains() => ArrayList.Contains(Count);

    [BenchmarkCategory("Contains")]
    [Benchmark]
    public bool DynamicArrayContains() => DynamicArray.Contains(Count);

    [BenchmarkCategory("BinarySearch")]
    [Benchmark(Baseline = true)]
    public int ListBinarySearch() => List.BinarySearch(Count - 1);

    [BenchmarkCategory("BinarySearch")]
    [Benchmark]
    public int ArrayListBinarySearch() => ArrayList.BinarySearch(Count - 1);

    [BenchmarkCategory("BinarySearch")]
    [Benchmark]
    public int DynamicArrayBinarySearch() => DynamicArray.IndexOfBinary(Count - 1);
}