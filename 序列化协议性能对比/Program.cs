// See https://aka.ms/new-console-template for more information

#define Seria 
#define DeSeria
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using BenchmarkDotNet.Running;
using DemoClassProto;
using Google.Protobuf;
using MemoryPack;
using MemoryPack.Compression;
using MessagePack;
using ProtoBuf;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using 序列化协议性能对比Benchmarks;


#if Seria
BenchmarkRunner.Run<SerializerPerformance>();
#endif
#if DeSeria
BenchmarkRunner.Run<DeserializerPerformance>();
#endif
var serializerPerformance = new SerializerPerformance();
Console.WriteLine($"TextJson:{Encoding.UTF8.GetBytes(serializerPerformance.TextJsonSerializer()).Length / 1024.0:F}KB");
Console.WriteLine($"ProtoBufDotNet:{serializerPerformance.ProtoBufDotNet() / 1024.0:F}KB");
Console.WriteLine($"GoogleProtobuf:{serializerPerformance.GoogleProtobuf() / 1024.0:F}KB");
Console.WriteLine($"MessagePack:{serializerPerformance.MessagePack() / 1024.0:F}KB");
Console.WriteLine($"MessagePackLz4Block:{serializerPerformance.MessagePackLz4Block() / 1024.0:F}KB");
Console.WriteLine($"MessagePackLz4BlockArray:{serializerPerformance.MessagePackLz4BlockArray() / 1024.0:F}KB");
Console.WriteLine($"MemoryPack:{serializerPerformance.MemoryPack() / 1024.0:F}KB");
Console.WriteLine($"MemoryPackBrotli:{serializerPerformance.MemoryPackBrotli() / 1024.0:F}KB");