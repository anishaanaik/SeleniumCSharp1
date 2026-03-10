using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace SeleniumCSharp1.Utility
{
    internal class ReadingXml
    {
        static void Main(string[] args)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "users.xml");
            XDocument doc = XDocument.Load(path);

            var users = doc.Descendants("User");
            foreach (var user in users)
            {
                string name = user.Element("Name").Value;
                string age = user.Element("Age").Value;
                Console.WriteLine($"Name: {name}, Age: {age}");
            }
           
        }
    }
}