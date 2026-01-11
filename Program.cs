using Dummy;
using System.Text.Json;

var obj1 = new Class1
{
    Target = Target.A,
    Value = new Value1(),
};

var obj2 = new Class2
{
    Target = Target.B,
    Value = new Value2(),
};

var payload1 = PayloadTranslator.ToPayload(obj1);

var json1 = JsonSerializer.Serialize(payload1);

var payload2 = PayloadTranslator.ToPayload(obj2);

var json2 = JsonSerializer.Serialize(payload2);

Console.WriteLine($"json1: {json1}\njson2: {json2}");