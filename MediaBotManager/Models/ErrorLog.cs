using System;
using Newtonsoft.Json;

namespace MediaBotManager.Models
{
    public class ErrorLog
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("taskId")]
        public int TaskId { get; set; }

        [JsonProperty("timestamp")]
        public DateTime Timestamp { get; set; }

        [JsonProperty("platform")]
        public string Platform { get; set; } = string.Empty;

        [JsonProperty("url")]
        public string Url { get; set; } = string.Empty;

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; } = string.Empty;

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; } = string.Empty;

        [JsonProperty("fullStackTrace")]
        public string FullStackTrace { get; set; } = string.Empty;

        [JsonProperty("cookiesFile")]
        public string CookiesFile { get; set; } = string.Empty;

        public string GetShortMessage()
        {
            return ErrorMessage.Length > 100 
                ? ErrorMessage.Substring(0, 100) + "..." 
                : ErrorMessage;
        }

        public string GetShortStackTrace()
        {
            return FullStackTrace.Length > 300 
                ? FullStackTrace.Substring(0, 300) + "..." 
                : FullStackTrace;
        }

        public override string ToString()
        {
            return $"Ошибка #{Id}: [{Platform}] {ErrorCode} - {GetShortMessage()}";
        }
    }
}
