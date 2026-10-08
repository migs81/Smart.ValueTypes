using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Smart.ValueTypes.Types.Units;

namespace Smart.ValueTypes.Benchmarks.Units
{
    [MemoryDiagnoser]
    [RankColumn]
    [Orderer(SummaryOrderPolicy.FastestToSlowest, MethodOrderPolicy.Alphabetical)]
    public class SpeedBenchmarks
    {
        [Benchmark]
        public void Speed_Constructor_Benchmark()
        {
            _ = new Speed(1_000_000);
        }
        
        [Benchmark]
        public void Speed_FromMeters_Benchmark()
        {
            _ = Speed.FromMetersPerSecond(10);
        }
        
        [Benchmark]
        public void Speed_TryFromMeters_Benchmark()
        {
            _ = Speed.TryFromKilometersPerHour(100, out _);
        }
    }
}
