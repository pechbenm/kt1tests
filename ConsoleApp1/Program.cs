using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ApiLab
{
    class Program
    {
        static readonly HttpClient Client = new HttpClient();
        static readonly StringBuilder Report = new StringBuilder();

        static void Main(string[] args)
        {
            Run().GetAwaiter().GetResult();
            Console.WriteLine("Нажмите Enter для выхода.");
            Console.ReadLine();
        }

        static async Task Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            string url = "https://jsonplaceholder.typicode.com/users";

            Report.AppendLine("# Отчёт: тестирование REST API");
            Report.AppendLine("Дата: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            Report.AppendLine("API: JSONPlaceholder. Инструмент: C#, HttpClient.");

            try
            {
                await Send("GET: список пользователей",
                    new HttpRequestMessage(HttpMethod.Get, url), 200, null);

                string body = "{\n  \"name\": \"Иван Петров\",\n" +
                              "  \"username\": \"ivanp\",\n" +
                              "  \"email\": \"ivan@example.com\"\n}";
                var post = new HttpRequestMessage(HttpMethod.Post, url);
                post.Content = new StringContent(body, Encoding.UTF8, "application/json");
                await Send("POST: добавление пользователя", post, 201, body);

                Report.AppendLine("\nПримечание: сервис имитирует создание записи и не сохраняет её.");
                File.WriteAllText("report.md", Report.ToString(), Encoding.UTF8);
                Console.WriteLine("Отчёт сохранён: " + Path.GetFullPath("report.md"));
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("Ошибка сети: " + e.Message);
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("Сервер не ответил вовремя.");
            }
        }

        static async Task Send(string title, HttpRequestMessage request, int expected, string sent)
        {
            HttpResponseMessage response = await Client.SendAsync(request);
            string text = await response.Content.ReadAsStringAsync();
            int code = (int)response.StatusCode;

            var part = new StringBuilder();
            part.AppendLine("\n## " + title);
            part.AppendLine("Запрос: " + request.Method + " " + request.RequestUri);
            if (sent != null)
                part.AppendLine("\nОтправленные данные:\n```json\n" + sent + "\n```");

            part.AppendLine("\n### Статус-код");
            part.AppendLine(code + " " + response.ReasonPhrase + " (ожидался " + expected + "): " +
                            (code == expected ? "проверка пройдена" : "проверка НЕ пройдена"));

            part.AppendLine("\n### Заголовки ответа\n```");
            foreach (var h in response.Headers)
                part.AppendLine(h.Key + ": " + string.Join(", ", h.Value));
            foreach (var h in response.Content.Headers)
                part.AppendLine(h.Key + ": " + string.Join(", ", h.Value));
            part.AppendLine("```");

            part.AppendLine("\n### Тело ответа\n```json\n" + text + "\n```");

            part.AppendLine("\n### Анализ");
            part.AppendLine("Content-Type: " + response.Content.Headers.ContentType);
            string start = text.TrimStart();
            part.AppendLine("Тип данных: " + (start.StartsWith("[") ? "JSON-массив" :
                            start.StartsWith("{") ? "JSON-объект" : "не JSON"));
            part.AppendLine("Размер тела: " + text.Length + " символов");

            Console.WriteLine(part.ToString());
            Report.Append(part.ToString());
        }
    }
}