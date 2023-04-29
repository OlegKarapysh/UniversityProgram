using BenchmarkDotNet.Running;
using University.Benchmarks;

BenchmarkRunner.Run<DynamicArrayBenchmarks>(args: args);