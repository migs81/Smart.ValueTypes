using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Smart.ValueTypes.Types.Units;

namespace Smart.ValueTypes.Benchmarks.Units
{
    [MemoryDiagnoser]
    [RankColumn]
    [Orderer(SummaryOrderPolicy.FastestToSlowest, MethodOrderPolicy.Alphabetical)]
    public class LengthBenchmarks
    {
        [Benchmark]
        public void Length_Constructor_Benchmark()
        {
            _ = new Length(1_234_567_890);
        }
        
        [Benchmark]
        public void Length_FromMeters_Benchmark()
        {
            _ = Length.FromMeters(10);
        }
        
        [Benchmark]
        public void Length_TryFromMeters_Benchmark()
        {
            _ = Length.TryFromMeters(10, out _);
        }
    }
}
