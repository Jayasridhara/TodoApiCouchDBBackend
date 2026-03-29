using System.Text.Json.Serialization;

namespace TodoApi.Models
{
    public class Todo
    {
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? _id { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? _rev { get; set; }

        public required string Title { get; set; }
        public bool IsCompleted { get; set; }
    }
}
