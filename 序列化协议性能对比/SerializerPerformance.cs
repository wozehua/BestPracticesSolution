using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using CommonUtils.SerializeUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 序列化协议性能对比Benchmarks
{
    [RPlotExporter]
    [GcForce(true)]
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
#pragma warning disable CA1822 // BenchmarkDotNet benchmark methods intentionally remain instance methods.
    public class SerializerPerformance
    {
        [Benchmark(Baseline = true)]
        public string TextJsonSerializer()
        {
            return SerializerUtils.TextJsonSerializer(TestData.Origin);
        }
        [Benchmark]
        public long ProtoBufDotNet()
        {
            using var stream = new MemoryStream(409600);
            SerializerUtils.ProtoBufDotNet(TestData.Origin, stream);
            return stream.Length;
        }

        [Benchmark]
        public long MessagePack()
        {
            var bytes = SerializerUtils.MessagePack(TestData.Origin);
            return bytes.Length;
        }

        [Benchmark]
        public long MessagePackLz4Block()
        {
            return SerializerUtils.MessagePackLz4Block(TestData.Origin).Length;
        }

        [Benchmark]
        public long MessagePackLz4BlockArray()
        {
            return SerializerUtils.MessagePackLz4BlockArray(TestData.Origin).Length;
        }

        [Benchmark]
        public long MemoryPack()
        {
            return SerializerUtils.MemoryPack(TestData.Origin).Length;
        }

        [Benchmark]
        public long MemoryPackBrotli()
        {
            return SerializerUtils.MemoryPackBrotli(TestData.Origin).Length;
        }

        [Benchmark]
        public long GoogleProtobuf()
        {
            return SerializerUtils.GoogleProtobuf(TestData.OriginProto).Length;
        }
    }
#pragma warning restore CA1822
}
