namespace PluggableScheduler.Infrastructure;

using System.Text.Json;
using System.Text.Json.Serialization;
using PluggableScheduler.Domain;

public sealed class JsonTaskRepository : ITaskRepository
{
    private readonly string _path;
    private readonly JsonSerializerOptions _opts;

    //Creates a new instance of the JsonTaskRepository class.
    public JsonTaskRepository(string path = "tasks.json")
    {
        _path = path;
        _opts = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new TaskItemConverter() }
        };
    }

    public List<TaskItem> LoadAll()
    {
        //If the file doesn't exist, return an empty list
        if (!File.Exists(_path)) return new();
        var json = File.ReadAllText(_path);
        return JsonSerializer.Deserialize<List<TaskItem>>(json, _opts) ?? new();
    }

    public void SaveAll(IEnumerable<TaskItem> tasks)
    {
        //Write the tasks to the file
        var json = JsonSerializer.Serialize(tasks.ToList(), _opts);
        File.WriteAllText(_path, json);
    }

    private sealed class TaskItemConverter : JsonConverter<TaskItem>
    {
        private const string Discriminator = "Type";

        public override TaskItem? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            //Read the root element
            using var doc = JsonDocument.ParseValue(ref reader);
            if (!doc.RootElement.TryGetProperty(Discriminator, out var typeProp))
                throw new JsonException("Missing type discriminator for TaskItem.");

            var t = typeProp.GetString();
            return t switch
            {
                "TaskItem" => ReadTask(doc.RootElement),
                "RecurringTask" => ReadRecurringTask(doc.RootElement),
                _ => throw new JsonException($"Unknown TaskItem type {t}")
            };
        }

        public override void Write(Utf8JsonWriter writer, TaskItem value, JsonSerializerOptions options)
        {
            //Write the root element
            using var doc = value switch
            {
                RecurringTask rt => BuildRecurringTask(rt),
                _ => BuildTask(value)
            };
            doc.WriteTo(writer);
        }

        private static JsonDocument BuildTask(TaskItem t)
        {
            //Build the JSON
            var json = JsonSerializer.Serialize(new
            {
                Type = "TaskItem",
                t.Id,
                t.Title,
                t.Priority,
                t.Due,
                t.EstimateMinutes,
                t.Tags,
                t.Completed
            });
            return JsonDocument.Parse(json);
        }

        private static JsonDocument BuildRecurringTask(RecurringTask rt)
        {
            //Build the JSON
            var json = JsonSerializer.Serialize(new
            {
                Type = "RecurringTask",
                rt.Id,
                rt.Title,
                rt.Priority,
                rt.Due,
                rt.EstimateMinutes,
                rt.Tags,
                rt.Completed,
                Rule = new { rt.Rule.Frequency, rt.Rule.Interval }
            });
            return JsonDocument.Parse(json);
        }

        // A private leaf just for deserialization of base (non-recurring) tasks
        private sealed class ConcreteTask : TaskItem
        {
            //Needed for deserialization
            public ConcreteTask(string title, int priority, DateTime? due, int estimateMinutes, IEnumerable<string>? tags)
                : base(title, priority, due, estimateMinutes, tags) { }
        }

        private static TaskItem ReadTask(JsonElement e)
        {
            //Read the root element
            var title = e.GetProperty("Title").GetString()!;
            var t = new ConcreteTask(
                title,
                e.GetProperty("Priority").GetInt32(),
                e.TryGetProperty("Due", out var dueEl) && dueEl.ValueKind != JsonValueKind.Null ? dueEl.GetDateTime() : (DateTime?)null,
                e.GetProperty("EstimateMinutes").GetInt32(),
                e.GetProperty("Tags").EnumerateArray().Select(a => a!.GetString()!).ToList()
            );
            if (e.TryGetProperty("Completed", out var c) && c.GetBoolean()) t.MarkComplete();
            typeof(TaskItem).GetProperty(nameof(TaskItem.Id))!.SetValue(t, e.GetProperty("Id").GetGuid());
            return t;
        }

        private static TaskItem ReadRecurringTask(JsonElement e)
        {
            //Read the root element
            var title = e.GetProperty("Title").GetString()!;
            var ruleEl = e.GetProperty("Rule");
            var rule = new RecurringRule(
                ruleEl.GetProperty("Frequency").GetString()!,
                ruleEl.GetProperty("Interval").GetInt32()
            );
            var t = new RecurringTask(
                title,
                rule,
                e.GetProperty("Priority").GetInt32(),
                e.TryGetProperty("Due", out var dueEl) && dueEl.ValueKind != JsonValueKind.Null ? dueEl.GetDateTime() : (DateTime?)null,
                e.GetProperty("EstimateMinutes").GetInt32(),
                e.GetProperty("Tags").EnumerateArray().Select(a => a!.GetString()!).ToList()
            );
            if (e.TryGetProperty("Completed", out var c) && c.GetBoolean()) t.MarkComplete();
            typeof(TaskItem).GetProperty(nameof(TaskItem.Id))!.SetValue(t, e.GetProperty("Id").GetGuid());
            return t;
        }
    }
}
