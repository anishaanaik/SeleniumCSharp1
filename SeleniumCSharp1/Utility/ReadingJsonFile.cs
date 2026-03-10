using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;
using System.Text;

namespace SeleniumCSharp1.Utility
{
    internal class ReadingJsonFile
    {
        public static void Main(string[] args)
        {
            string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "appsettings.json");
            string jtext=File.ReadAllText(path);
            JObject json=JObject.Parse(jtext);
            
            string url = json["AppSettings"]["BaseUrl"].ToString();
            string username = json["AppSettings"]["Username"].ToString();
            string password = json["AppSettings"]["Password"].ToString();
            int wait = int.Parse(json["AppSettings"]["ImplicitWait"].ToString());

            Console.WriteLine(url);
            Console.WriteLine(username);
            Console.WriteLine(password);
            Console.WriteLine(wait);
        }
    }
}
