using System;
using System.Text.Json.Serialization;
namespace Notatnik.Models
{
    public class CounterModel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public int Value { get; set; }
        public int InitialValue { get; set; }
        public string ColorHex { get; set; } = "#FFFFFF";
    }
}
