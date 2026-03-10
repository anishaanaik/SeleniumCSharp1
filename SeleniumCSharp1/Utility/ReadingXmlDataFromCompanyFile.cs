using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace SeleniumCSharp1.Utility
{
    internal class ReadingXmlDataFromCompanyFile
    {
        static void Main(string[] args)
        {
           string path= Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "CompanyData.xml");
            //readWholeData(path, "Departments");
            Console.WriteLine(readSpecificdata(path,"Avika"));
        }
        public static string readWholeData(string filepath,string elementName)
        {
            XDocument doc = XDocument.Load(filepath);
            return doc.Descendants(elementName).
                FirstOrDefault()?
                .Value
                .Trim();

        }

        public static string readSpecificdata(string filepath,string specificElement)
        {
            XDocument doc = XDocument.Load(filepath);

            var role = doc.Descendants("Employee")
                        .FirstOrDefault(emp => emp.Element("Name")?.Value == specificElement)
                        ?.Element("Role")?.Value;

            return role;

        }
    }
}
