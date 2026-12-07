using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Parser
{
    public class Program
    {
        static string latestJson = "[]";
        static void Main()
        {
            CultureInfo ru = new CultureInfo("ru-RU");
            Trace.Listeners.Add(new TextWriterTraceListener("log.txt"));
            Trace.AutoFlush = true;

            Console.WriteLine("Введите преиод обновления");
            int second = int.Parse(Console.ReadLine());
            
            Console.WriteLine("Введите дату нвоости");
            DateTime Date = DateTime.ParseExact(Console.ReadLine(), "dd.MM.yyyy", null);

            HttpClient client = new HttpClient();

            Task.Run(() =>
            {
                TcpListener server = new TcpListener(IPAddress.Any, 5000);
                server.Start();
                while (true)
                {
                    using TcpClient client = server.AcceptTcpClient();
                    using NetworkStream stream = client.GetStream();

                    Byte[] data = Encoding.UTF8.GetBytes(latestJson);
                    stream.Write(data, 0, data.Length);
                }
            });

            while (true)
            {
                HttpResponseMessage response = client.GetAsync("https://pspu.ru/about_the_university/news/").Result;
                string html = response.Content.ReadAsStringAsync().Result;

                Trace.WriteLine("Status" + response.StatusCode);
                Trace.WriteLine("html" + html);

                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(html);
                var cards = doc.DocumentNode.SelectNodes("//div[contains(@class, 'news__item')]");
                List<NewItem> newList = new List<NewItem>();
                foreach (var card in cards)
                {
                    var TitleNode = card.SelectSingleNode(".//div[contains(@class, 'news__title')]");
                    var DiscNode = card.SelectSingleNode(".//p");
                    var DateNode = card.SelectSingleNode(".//div[contains(@class, 'news__date')]");
                    var LinkNode = card.SelectSingleNode(".//a");
                    var ElementNode = card.SelectSingleNode(".//div[contains(@class, 'badge')]");

                    if (TitleNode == null || DiscNode == null || DateNode == null || LinkNode == null)
                        continue;

                    string title = TitleNode.InnerText.Trim();
                    string desc = DiscNode.InnerText.Trim();
                    string datetext = DateNode.InnerText.Trim();
                    DateTime date = DateTime.Parse(datetext, ru);
                    string link = "https://pspu.ru" + LinkNode.GetAttributeValue("href", "");
                    string element = "Нет тега";

                    if (ElementNode != null)
                    {
                        element = ElementNode.InnerText.Trim();
                    }
                    if (Date.Day != date.Day || Date.Month != date.Month || Date.Year != date.Year)
                        continue;

                    Console.WriteLine($"{title} \n {desc} | {date:dd.MM.yyyy} | {link} ====== {element} ====== \n \n \n");
                    newList.Add(new NewItem(title, desc, date, link, element));
                }
                latestJson = JsonSerializer.Serialize(newList);
                Thread.Sleep(second * 1000);
            }
        }
    }
}