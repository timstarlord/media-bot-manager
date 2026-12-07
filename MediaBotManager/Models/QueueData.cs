using System.Collections.Generic;
using Newtonsoft.Json;

namespace MediaBotManager.Models
{
    public class Statistics
    {
        [JsonProperty("totalTasks")]
        public int TotalTasks { get; set; }

        [JsonProperty("completedTasks")]
        public int CompletedTasks { get; set; }

        [JsonProperty("failedTasks")]
        public int FailedTasks { get; set; }

        [JsonProperty("pendingTasks")]
        public int PendingTasks { get; set; }

        public double GetSuccessRate()
        {
            if (TotalTasks == 0) return 0;
            return (double)CompletedTasks / TotalTasks * 100;
        }

        public override string ToString()
        {
            return $"Всего: {TotalTasks}, Выполнено: {CompletedTasks}, Ошибок: {FailedTasks}, В очереди: {PendingTasks}";
        }
    }

    public class QueueData
    {
        [JsonProperty("tasks")]
        public List<DownloadTask> Tasks { get; set; } = new();

        [JsonProperty("errors")]
        public List<ErrorLog> Errors { get; set; } = new();

        [JsonProperty("statistics")]
        public Statistics Statistics { get; set; } = new();

        public bool HasErrors => Errors.Count > 0;
        public bool HasPendingTasks => Statistics.PendingTasks > 0;
    }
}
