using BenchmarkDotNet.Running;
using UrlShortenerLib;

namespace UrlShortenerBenchmarks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BenchmarkRunner.Run<UrlShortenerBenchmarks>();
        }
    }
}