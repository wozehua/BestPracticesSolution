using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using CommonUtils.SerializeUtils;
using DemoClassProto;
using MemoryPack;
using MemoryPack.Compression;
using MessagePack;
using Microsoft.Diagnostics.Tracing.Parsers.MicrosoftWindowsTCPIP;
using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using 序列化协议性能对比Benchmarks.Model;

namespace 序列化协议性能对比Benchmarks
{
    [GcForce(true)]
    [RPlotExporter]
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
#pragma warning disable CA1822 // BenchmarkDotNet benchmark methods intentionally remain instance methods.
    public class DeserializerPerformance
    {
        private static readonly string RawJson = SerializerUtils.TextJsonSerializer(TestData.Origin);
        private static readonly byte[] RawGoogleProtobuf = SerializerUtils.GoogleProtobuf(TestData.OriginProto);
        private static readonly byte[] RawMsgPack = SerializerUtils.MessagePack(TestData.Origin);
        private static readonly byte[] RawMsgPackLz4B = SerializerUtils.MessagePackLz4Block(TestData.Origin);
        private static readonly byte[] RawMsgPackLz4BA = SerializerUtils.MessagePackLz4BlockArray(TestData.Origin);
        private static readonly byte[] RawMemoryPack = SerializerUtils.MemoryPack(TestData.Origin);
        private static readonly byte[] RawMemoryPackBrotli = SerializerUtils.MemoryPackBrotli(TestData.Origin);

        /// <summary>
        /// 使用 System.Text.Json 进行 JSON 反序列化的基准测试方法
        /// </summary>
        /// <returns>反序列化后的 DemoClass 数组</returns>
        /// <remarks>
        /// 作为基准测试的基线（Baseline = true），其他序列化方法的性能将与此进行对比
        /// </returns>
        [Benchmark(Baseline = true)]
        public DemoClass[] TextJsonDeserialize()
        {
            return JsonSerializer.Deserialize<DemoClass[]>(RawJson)!;
        }

        [Benchmark]
        public DemoClassArrayProto GoogleProtobuf()
        {
            return DemoClassArrayProto.Parser.ParseFrom(RawGoogleProtobuf);
        }

        [Benchmark]
        public DemoClass[] ProtobufDotNet()
        {
            using var stream = new MemoryStream(RawGoogleProtobuf);
            return Serializer.Deserialize<DemoClass[]>(stream);
        }
        [Benchmark]
        public DemoClass[] MessagePack()
        {
            return MessagePackSerializer.Deserialize<DemoClass[]>(RawMsgPack);
        }

        [Benchmark]
        public DemoClass[] MessagePackLz4Block()
        {
            return MessagePackSerializer.Deserialize<DemoClass[]>(RawMsgPackLz4B, SerializerUtils.MpLz4BOptions);
        }

        [Benchmark]
        public DemoClass[] MessagePackLz4BlockArray()
        {
            return MessagePackSerializer.Deserialize<DemoClass[]>(RawMsgPackLz4BA, SerializerUtils.MpLz4BaOptions);
        }

        [Benchmark]
        public DemoClass[] MemoryPack()
        {
            return MemoryPackSerializer.Deserialize<DemoClass[]>(RawMemoryPack)!;
        }

        [Benchmark]
        public DemoClass[] MemoryPackBrotli()
        {
            using var decompressor = new BrotliDecompressor();
            var decompressedBuffer = decompressor.Decompress(RawMemoryPackBrotli);
            return MemoryPackSerializer.Deserialize<DemoClass[]>(decompressedBuffer)!;
        }

    }
#pragma warning restore CA1822
}