using System;
using MediaBotManager.Services;
using MediaBotManager.UI;

namespace MediaBotManager
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var queueFilePath = "/opt/telegram-bot/queue.json";
                var queueService = new QueueService(queueFilePath);
                var menu = new MainMenu(queueService);
                
                menu.Show();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
                Console.WriteLine($"Стек: {ex.StackTrace}");
            }
        }
    }
}
