using System;
using Newtonsoft.Json;

namespace MediaBotManager.Models
{
    public class DownloadTask
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; } = string.Empty;

        [JsonProperty("platform")]
        public string Platform { get; set; } = string.Empty;

        [JsonProperty("status")]
        public string Status { get; set; } = "pending";

        [JsonProperty("addedBy")]
        public string AddedBy { get; set; } = string.Empty;

        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("completedAt")]
        public DateTime? CompletedAt { get; set; }

        [JsonProperty("resultPath")]
        public string? ResultPath { get; set; }

        [JsonProperty("error")]
        public string? Error { get; set; }

        public bool IsCompleted => Status == "completed";
        public bool IsFailed => Status == "error";
        public bool IsPending => Status == "pending";
        public bool IsProcessing => Status == "processing";

        public string GetStatusEmoji()
        {
            return Status switch
            {
                "completed" => "✓",
                "error" => "✗",
                "processing" => "⏳",
                "pending" => "⏸",
                _ => "?"
            };
        }

        public string GetStatusColor()
        {
            return Status switch
            {
                "completed" => "green",
                "error" => "red",
                "processing" => "yellow",
                "pending" => "white",
                _ => "white"
            };
        }

        public override string ToString()
        {
            return $"#{Id} [{Platform}] {Url} - {Status}";
        }
    }
}
