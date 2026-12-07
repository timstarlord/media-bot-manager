using System;
using System.Linq;
using Spectre.Console;
using MediaBotManager.Services;
using MediaBotManager.Models;

namespace MediaBotManager.UI
{
    public class MainMenu
    {
        private readonly QueueService _queueService;
        private readonly ExportService _exportService;

        public MainMenu(QueueService queueService)
        {
            _queueService = queueService ?? throw new ArgumentNullException(nameof(queueService));
            _exportService = new ExportService(queueService);
        }

        public void Show()
        {
            while (true)
            {
                try
                {
                    AnsiConsole.Clear();
                    ShowHeader();
                    
                    var choice = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                            .Title("[bold]Выберите действие:[/]")
                            .AddChoices(new[] {
                                "📋 Список задач",
                                "➕ Добавить задачу",
                                "❌ Просмотр ошибок",
                                "📊 Статистика",
                                "📤 Экспорт данных",
                                "🚪 Выход"
                            }));

                    switch (choice)
                    {
                        case "📋 Список задач": ShowTasks(); break;
                        case "➕ Добавить задачу": AddTask(); break;
                        case "❌ Просмотр ошибок": ShowErrors(); break;
                        case "📊 Статистика": ShowStatistics(); break;
                        case "📤 Экспорт данных": ExportMenu(); break;
                        case "🚪 Выход": 
                            AnsiConsole.MarkupLine("[dim]До свидания![/]");
                            return;
                    }
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]Ошибка:[/] {ex.Message}");
                    AnsiConsole.Prompt(new TextPrompt<string>("[dim]Нажмите Enter для продолжения...[/]").AllowEmpty());
                }
            }
        }

        private void ShowHeader()
        {
            var stats = _queueService.GetStatistics();
            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Blue)
                .AddColumn("[bold]Метрика[/]")
                .AddColumn("[bold]Значение[/]")
                .AddRow("Всего задач", stats.TotalTasks.ToString())
                .AddRow("[green]✓ Выполнено[/]", stats.CompletedTasks.ToString())
                .AddRow("[red]✗ Ошибок[/]", stats.FailedTasks.ToString())
                .AddRow("[yellow]⏳ В очереди[/]", stats.PendingTasks.ToString());

            AnsiConsole.Write(new Panel(table)
                .Header("[bold blue]📊 Media Bot Manager[/]")
                .Border(BoxBorder.Rounded));
            AnsiConsole.WriteLine();
        }

        private void ShowTasks()
        {
            var filter = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold]Фильтр задач:[/]")
                    .AddChoices(new[] { 
                        "Все задачи", 
                        "Только выполненные", 
                        "Только ошибки", 
                        "В очереди", 
                        "По платформе", 
                        "Поиск по URL", 
                        "Назад" 
                    }));

            if (filter == "Назад") return;

            var tasks = filter switch
            {
                "Только выполненные" => _queueService.GetTasksByStatus("completed"),
                "Только ошибки" => _queueService.GetTasksByStatus("error"),
                "В очереди" => _queueService.GetTasksByStatus("pending"),
                "По платформе" => FilterByPlatform(),
                "Поиск по URL" => SearchByUrl(),
                _ => _queueService.GetAllTasks()
            };

            if (tasks.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]Задач не найдено.[/]");
                AnsiConsole.Prompt(new TextPrompt<string>("[dim]Нажмите Enter...[/]").AllowEmpty());
                return;
            }

            var table = new Table()
                .Border(TableBorder.Rounded)
                .AddColumn("ID")
                .AddColumn("Платформа")
                .AddColumn("URL")
                .AddColumn("Статус")
                .AddColumn("Дата");

            foreach (var task in tasks.Take(20))
            {
                var statusColor = task.GetStatusColor();
                var statusEmoji = task.GetStatusEmoji();
                var urlDisplay = task.Url.Length > 40 ? task.Url.Substring(0, 40) + "..." : task.Url;
                
                table.AddRow(
                    task.Id.ToString(),
                    task.Platform,
                    urlDisplay,
                    $"[{statusColor}]{statusEmoji} {task.Status}[/]",
                    task.CreatedAt.ToString("dd.MM.yy HH:mm")
                );
            }

            AnsiConsole.Write(table);
            
            if (tasks.Count > 20)
            {
                AnsiConsole.MarkupLine($"[dim]Показано 20 из {tasks.Count} задач.[/]");
            }
            
            AnsiConsole.Prompt(new TextPrompt<string>("[dim]Нажмите Enter...[/]").AllowEmpty());
        }

        private System.Collections.Generic.List<DownloadTask> FilterByPlatform()
        {
            var platforms = _queueService.GetUniquePlatforms();
            if (platforms.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]Нет доступных платформ.[/]");
                return new System.Collections.Generic.List<DownloadTask>();
            }

            var platform = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold]Выберите платформу:[/]")
                    .AddChoices(platforms));
            
            return _queueService.GetTasksByPlatform(platform);
        }

        private System.Collections.Generic.List<DownloadTask> SearchByUrl()
        {
            var query = AnsiConsole.Ask<string>("Введите часть URL или название платформы:");
            return _queueService.SearchTasks(query);
        }

        private void AddTask()
        {
            var url = AnsiConsole.Ask<string>("Введите URL:");
            
            if (string.IsNullOrWhiteSpace(url))
            {
                AnsiConsole.MarkupLine("[red]URL не может быть пустым.[/]");
                AnsiConsole.Prompt(new TextPrompt<string>("[dim]Нажмите Enter...[/]").AllowEmpty());
                return;
            }

            var platforms = new[] { "Instagram", "TikTok", "YouTube", "Twitter", "VK", "Facebook", "Pinterest", "Threads" };
            var platform = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold]Выберите платформу:[/]")
                    .AddChoices(platforms));
            
            var task = _queueService.AddTask(url, platform, "admin");
            
            var panel = new Panel(
                $"[bold]ID:[/] {task.Id}\n" +
                $"[bold]URL:[/] {task.Url}\n" +
                $"[bold]Платформа:[/] {task.Platform}\n" +
                $"[bold]Статус:[/] [yellow]{task.Status}[/]")
                .Header("[green]✓ Задача добавлена[/]")
                .Border(BoxBorder.Rounded);
            
            AnsiConsole.Write(panel);
            AnsiConsole.MarkupLine("[dim]Python бот подхватит её автоматически.[/]");
            AnsiConsole.Prompt(new TextPrompt<string>("[dim]Нажмите Enter...[/]").AllowEmpty());
        }

        private void ShowErrors()
        {
            var errors = _queueService.GetAllErrors();
            
            if (errors.Count == 0)
            {
                AnsiConsole.MarkupLine("[green]✓ Ошибок нет![/]");
                AnsiConsole.Prompt(new TextPrompt<string>("[dim]Нажмите Enter...[/]").AllowEmpty());
                return;
            }

            AnsiConsole.MarkupLine($"[bold]Последние {Math.Min(10, errors.Count)} ошибок:[/]");
            AnsiConsole.WriteLine();

            foreach (var error in errors.TakeLast(10))
            {
                var stackPreview = error.GetShortStackTrace();
                var panel = new Panel(
                    $"[bold]URL:[/] {error.Url}\n" +
                    $"[bold]Код ошибки:[/] [red]{error.ErrorCode}[/]\n" +
                    $"[bold]Сообщение:[/] {error.GetShortMessage()}\n" +
                    $"[bold]Cookies:[/] {error.CookiesFile}\n" +
                    $"[dim]Полный стек:[/]\n{stackPreview}")
                    .Header($"[red]Ошибка #{error.Id}[/] - {error.Timestamp:dd.MM.yy HH:mm}")
                    .Border(BoxBorder.Rounded);
                
                AnsiConsole.Write(panel);
                AnsiConsole.WriteLine();
            }
            
            AnsiConsole.Prompt(new TextPrompt<string>("[dim]Нажмите Enter...[/]").AllowEmpty());
        }

        private void ShowStatistics()
        {
            var stats = _queueService.GetStatistics();
            var tasks = _queueService.GetAllTasks();
            
            var platformStats = tasks
                .GroupBy(t => t.Platform)
                .Select(g => new { 
                    Platform = g.Key, 
                    Count = g.Count(),
                    Completed = g.Count(t => t.IsCompleted),
                    Failed = g.Count(t => t.IsFailed)
                })
                .OrderByDescending(x => x.Count);

            var table = new Table()
                .Border(TableBorder.Rounded)
                .AddColumn("[bold]Показатель[/]")
                .AddColumn("[bold]Значение[/]")
                .AddRow("Всего задач", stats.TotalTasks.ToString())
                .AddRow("[green]Выполнено[/]", stats.CompletedTasks.ToString())
                .AddRow("[red]Ошибок[/]", stats.FailedTasks.ToString())
                .AddRow("[yellow]В очереди[/]", stats.PendingTasks.ToString())
                .AddRow("Процент успеха", $"{stats.GetSuccessRate():F1}%");

            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();
            
            if (platformStats.Any())
            {
                AnsiConsole.MarkupLine("[bold]По платформам:[/]");
                
                var platformTable = new Table()
                    .Border(TableBorder.Rounded)
                    .AddColumn("Платформа")
                    .AddColumn("Всего")
                    .AddColumn("[green]Выполнено[/]")
                    .AddColumn("[red]Ошибок[/]");
                
                foreach (var p in platformStats)
                {
                    platformTable.AddRow(p.Platform, p.Count.ToString(), p.Completed.ToString(), p.Failed.ToString());
                }
                
                AnsiConsole.Write(platformTable);
            }
            
            AnsiConsole.Prompt(new TextPrompt<string>("[dim]Нажмите Enter...[/]").AllowEmpty());
        }

        private void ExportMenu()
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold]Что экспортировать?[/]")
                    .AddChoices(new[] { "Задачи в CSV", "Ошибки в CSV", "Статистика в TXT", "Назад" }));

            if (choice == "Назад") return;

            try
            {
                var path = choice switch
                {
                    "Задачи в CSV" => _exportService.ExportTasksToCsv("/opt/telegram-bot/tasks_export.csv"),
                    "Ошибки в CSV" => _exportService.ExportErrorsToCsv("/opt/telegram-bot/errors_export.csv"),
                    "Статистика в TXT" => _exportService.ExportStatisticsToTxt("/opt/telegram-bot/statistics_export.txt"),
                    _ => ""
                };

                if (!string.IsNullOrEmpty(path))
                {
                    AnsiConsole.MarkupLine($"[green]✓ Экспортировано в:[/] {path}");
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Ошибка экспорта:[/] {ex.Message}");
            }
            
            AnsiConsole.Prompt(new TextPrompt<string>("[dim]Нажмите Enter...[/]").AllowEmpty());
        }
    }
}
