using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using MediaBotManager.Models;
using Newtonsoft.Json;

namespace MediaBotManager.Services
{
    public class QueueService
    {
        private readonly string _queueFilePath;

        public QueueService(string queueFilePath)
        {
            if (string.IsNullOrWhiteSpace(queueFilePath))
                throw new ArgumentException("Путь к файлу очереди не может быть пустым", nameof(queueFilePath));
            
            _queueFilePath = queueFilePath;
        }

        public QueueData LoadData()
        {
            try
            {
                if (File.Exists(_queueFilePath))
                {
                    var json = File.ReadAllText(_queueFilePath);
                    return JsonConvert.DeserializeObject<QueueData>(json) ?? new QueueData();
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Ошибка парсинга JSON: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Ошибка чтения файла: {ex.Message}");
            }
            return new QueueData();
        }

        public void SaveData(QueueData data)
        {
            try
            {
                var json = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(_queueFilePath, json);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Ошибка сохранения файла: {ex.Message}");
            }
        }

        public List<DownloadTask> GetAllTasks()
        {
            return LoadData().Tasks;
        }

        public List<DownloadTask> GetTasksByStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                throw new ArgumentException("Статус не может быть пустым", nameof(status));
            
            return LoadData().Tasks
                .Where(t => t.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<DownloadTask> GetTasksByPlatform(string platform)
        {
            if (string.IsNullOrWhiteSpace(platform))
                throw new ArgumentException("Платформа не может быть пустой", nameof(platform));
            
            return LoadData().Tasks
                .Where(t => t.Platform.Equals(platform, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<DownloadTask> SearchTasks(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return GetAllTasks();
            
            return LoadData().Tasks
                .Where(t => t.Url.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                            t.Platform.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                            t.AddedBy.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<DownloadTask> GetSortedTasks(bool descending = true)
        {
            var tasks = LoadData().Tasks;
            return descending 
                ? tasks.OrderByDescending(t => t.CreatedAt).ToList()
                : tasks.OrderBy(t => t.CreatedAt).ToList();
        }

        public List<DownloadTask> GetSortedByPlatform()
        {
            return LoadData().Tasks
                .OrderBy(t => t.Platform)
                .ThenByDescending(t => t.CreatedAt)
                .ToList();
        }

        public List<ErrorLog> GetAllErrors()
        {
            return LoadData().Errors;
        }

        public List<ErrorLog> GetErrorsByPlatform(string platform)
        {
            if (string.IsNullOrWhiteSpace(platform))
                throw new ArgumentException("Платформа не может быть пустой", nameof(platform));
            
            return LoadData().Errors
                .Where(e => e.Platform.Equals(platform, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public Statistics GetStatistics()
        {
            return LoadData().Statistics;
        }

        public DownloadTask AddTask(string url, string platform, string addedBy)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("URL не может быть пустым", nameof(url));
            if (string.IsNullOrWhiteSpace(platform))
                throw new ArgumentException("Платформа не может быть пустой", nameof(platform));
            if (string.IsNullOrWhiteSpace(addedBy))
                throw new ArgumentException("Имя добавившего не может быть пустым", nameof(addedBy));

            var data = LoadData();
            var task = new DownloadTask
            {
                Id = data.Tasks.Count > 0 ? data.Tasks.Max(t => t.Id) + 1 : 1,
                Url = url,
                Platform = platform,
                Status = "pending",
                AddedBy = addedBy,
                CreatedAt = DateTime.Now
            };
            data.Tasks.Add(task);
            data.Statistics.TotalTasks++;
            data.Statistics.PendingTasks++;
            SaveData(data);
            return task;
        }

        public bool DeleteTask(int taskId)
        {
            var data = LoadData();
            var task = data.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task == null) return false;

            data.Tasks.Remove(task);
            
            if (task.IsCompleted) data.Statistics.CompletedTasks = Math.Max(0, data.Statistics.CompletedTasks - 1);
            else if (task.IsFailed) data.Statistics.FailedTasks = Math.Max(0, data.Statistics.FailedTasks - 1);
            else if (task.IsPending) data.Statistics.PendingTasks = Math.Max(0, data.Statistics.PendingTasks - 1);
            
            data.Statistics.TotalTasks = Math.Max(0, data.Statistics.TotalTasks - 1);
            SaveData(data);
            return true;
        }

        public List<string> GetUniquePlatforms()
        {
            return LoadData().Tasks
                .Select(t => t.Platform)
                .Distinct()
                .OrderBy(p => p)
                .ToList();
        }
    }
}
