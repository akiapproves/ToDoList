using System;
using Newtonsoft.Json;

namespace ToDoList
{
    public class TodoItem
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsCompleted { get; set; }

        [JsonIgnore]
        public string DisplayText => $"{Title} - {CreatedAt:HH:mm dd.MM.yyyy}";

        [JsonIgnore]
        public string DisplayTextWithStatus => $"{(IsCompleted ? "✓" : "○")} {Title} - {CreatedAt:HH:mm dd.MM.yyyy}";

        public TodoItem()
        {
            CreatedAt = DateTime.Now;
        }

        public TodoItem(string title, string description) : this()
        {
            Title = title;
            Description = description;
        }
    }
}