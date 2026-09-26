using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Smart.ValueTypes.Types.Units;

namespace Smart.ValueTypes.Benchmarks.Units
{
    [MemoryDiagnoser]
    [RankColumn]
    [Orderer(SummaryOrderPolicy.FastestToSlowest, MethodOrderPolicy.Alphabetical)]
    public class MassBenchmarks
    {
        [Benchmark]
        public void Mass_Constructor_Benchmark()
        {
            _ = new Mass(1_234_567_890);
        }
        
        [Benchmark]
        public void Mass_FromKilograms_Benchmark()
        {
            _ = Mass.FromKilograms(10);
        }
        
        [Benchmark]
        public void Mass_TryFromKilograms_Benchmark()
        {
            _ = Mass.TryFromKilograms(10, out _);
        }
    }
}
