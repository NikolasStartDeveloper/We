using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace WeatherParcer
{
    class Parcer
    {
        static async Task Main(string[] args)
        {
            string APIKey = "59c1dce843308e5d67aae48ffeb984ca"; 
            string city = Console.ReadLine();
            string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={APIKey}&units=metric&lang=ru";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string response = await client.GetStringAsync(url);
                    JObject weatherData = JObject.Parse(response);
                    string humidity = weatherData["main"]["humidity"].ToString();
                    string feels_like = weatherData["main"]["feels_like"].ToString();
                    string description = weatherData["weather"][0]["description"].ToString();
                    string temperature = weatherData["main"]["temp"].ToString();

                    Console.WriteLine($"Погода в {city}: {description}, температура: {temperature}°C,влажность {humidity}, ощущается как : {feels_like}ит ");
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine(ex.Message);
                }
               
            }

           
            Console.ReadKey();
        }
    }
}
