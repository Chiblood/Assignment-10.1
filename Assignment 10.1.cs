/* Assignment 10.1
Create any user defined class of your choice like Student, Customer etc. Add 3 properties in it (of your choice). Serialize and deserialize the object of this class by Binary, XML, JSON format.
*/


namespace Assignment_10._1
{
    using System;
    using System.IO;
    using System.Xml.Serialization;

    public class Player
    {
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? Team { get; set; }


        public static void Main(string[] args)
        {
            Player player = new Player
            {
                Name = "Lionel Messi",
                Age = 34,
                Team = "Paris Saint-Germain"
            };

            // Serialize to XML
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(Player));
            using (StringWriter textWriter = new StringWriter())
            {
                xmlSerializer.Serialize(textWriter, player);
                string xmlOutput = textWriter.ToString();
                Console.WriteLine("XML Serialization:");
                Console.WriteLine(xmlOutput);
            }

            // Deserialize from XML
            string xmlData = @"<Player><Name>Lionel Messi</Name><Age>34</Age><Team>Paris Saint-Germain</Team></Player>";
            using (StringReader textReader = new StringReader(xmlData))
            {
                Player? deserializedPlayer = (Player?)xmlSerializer.Deserialize(textReader);
                if (deserializedPlayer != null)
                {
                    Console.WriteLine("XML Deserialization:");
                    Console.WriteLine($"Name: {deserializedPlayer.Name}, Age: {deserializedPlayer.Age}, Team: {deserializedPlayer.Team}");
                }
            }
        }
    }
}