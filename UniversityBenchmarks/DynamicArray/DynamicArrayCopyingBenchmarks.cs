using BenchmarkDotNet.Attributes;

namespace University.Benchmarks.DynamicArray;

public class DynamicArrayCopyingBenchmarks : DynamicArrayBenchmarksBase
{
    private int[] _target = Array.Empty<int>();

    public override void Setup()
    {
        base.Setup();
        _target = new int[Count];
    }

    [BenchmarkCategory("CopyTo")]
    [Benchmark(Baseline = true)]
    public void ListCopyTo() => List.CopyTo(_target, 0);

    [BenchmarkCategory("CopyTo")]
    [Benchmark]
    public void ArrayListCopyTo() => ArrayList.CopyTo(_target, 0);

    [BenchmarkCategory("CopyTo")]
    [Benchmark]
    public void DynamicArrayCopyTo() => DynamicArray.CopyTo(_target, 0);

    [BenchmarkCategory("Clone")]
    [Benchmark(Baseline = true)]
    public object ListClone() => new List<int>(List);

    [BenchmarkCategory("Clone")]
    [Benchmark]
    public object ArrayListClone() => ArrayList.Clone();

    [BenchmarkCategory("Clone")]
    [Benchmark]
    public object DynamicArrayClone() => DynamicArray.Clone();
}