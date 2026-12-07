using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using MediaBotManager.Models;

namespace MediaBotManager.Services
{
    public class ExportService
    {
        private readonly QueueService _queueService;

        public ExportService(QueueService queueService)
        {
            _queueService = queueService ?? throw new ArgumentNullException(nameof(queueService));
        }

        public string ExportTasksToCsv(string outputPath)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
                throw new ArgumentException("Путь не может быть пустым", nameof(outputPath));

            var tasks = _queueService.GetAllTasks();
            var sb = new StringBuilder();
            
            sb.AppendLine("ID;URL;Platform;Status;AddedBy;CreatedAt;CompletedAt;ResultPath");

            foreach (var task in tasks)
            {
                var url = EscapeCsv(task.Url);
                var resultPath = EscapeCsv(task.ResultPath ?? "");
                var completedAt = task.CompletedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                
                sb.AppendLine($"{task.Id};{url};{task.Platform};{task.Status};{task.AddedBy};{task.CreatedAt:yyyy-MM-dd HH:mm:ss};{completedAt};{resultPath}");
            }

            File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
            return outputPath;
        }

        public string ExportErrorsToCsv(string outputPath)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
                throw new ArgumentException("Путь не может быть пустым", nameof(outputPath));

            var errors = _queueService.GetAllErrors();
            var sb = new StringBuilder();
            
            sb.AppendLine("ID;TaskId;Timestamp;Platform;URL;ErrorCode;ErrorMessage;CookiesFile");

            foreach (var error in errors)
            {
                var url = EscapeCsv(error.Url);
                var message = EscapeCsv(error.ErrorMessage);
                
                sb.AppendLine($"{error.Id};{error.TaskId};{error.Timestamp:yyyy-MM-dd HH:mm:ss};{error.Platform};{url};{error.ErrorCode};{message};{error.CookiesFile}");
            }

            File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
            return outputPath;
        }

        public string ExportStatisticsToTxt(string outputPath)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
                throw new ArgumentException("Путь не может быть пустым", nameof(outputPath));

            var stats = _queueService.GetStatistics();
            var tasks = _queueService.GetAllTasks();
            var platforms = _queueService.GetUniquePlatforms();

            var sb = new StringBuilder();
            sb.AppendLine("=== СТАТИСТИКА MEDIA BOT MANAGER ===");
            sb.AppendLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine("--- ОБЩАЯ СТАТИСТИКА ---");
            sb.AppendLine($"Всего задач: {stats.TotalTasks}");
            sb.AppendLine($"Выполнено: {stats.CompletedTasks}");
            sb.AppendLine($"Ошибок: {stats.FailedTasks}");
            sb.AppendLine($"В очереди: {stats.PendingTasks}");
            sb.AppendLine($"Процент успеха: {stats.GetSuccessRate():F1}%");
            sb.AppendLine();
            sb.AppendLine("--- ПО ПЛАТФОРМАМ ---");

            foreach (var platform in platforms)
            {
                var platformTasks = tasks.FindAll(t => t.Platform == platform);
                var completed = platformTasks.FindAll(t => t.IsCompleted).Count;
                var failed = platformTasks.FindAll(t => t.IsFailed).Count;
                sb.AppendLine($"{platform}: всего {platformTasks.Count}, выполнено {completed}, ошибок {failed}");
            }

            File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
            return outputPath;
        }

        private string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(";") || value.Contains("\"") || value.Contains("\n"))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }
    }
}
