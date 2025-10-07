using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Xml;
using BikeFactoryBusLayer;
namespace BikeFactoryDataLayer
{
    public class FileManager
    {
        private static String xmlFilePath = @"../../../bikes.xml";

        public static void Serialize(List<Bike> listOfItems) //WriteXMLFile
        {
            XmlWriter xmlWriter = XmlWriter.Create(xmlFilePath);

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Bike>));

            xmlSerializer.Serialize(xmlWriter, listOfItems);

            xmlWriter.Close();
        }

        public static List<Bike>? Deserialize() //ReadXMLFile
        {
            List<Bike>? listFromFile = new List<Bike>();

            StreamReader streamReader = new StreamReader(xmlFilePath);

            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Bike>));

            listFromFile = (List<Bike>)xmlSerializer.Deserialize(streamReader);

            streamReader.Close();

            if (listFromFile != null)
                return listFromFile;
            else return null;

        }
    }
}
