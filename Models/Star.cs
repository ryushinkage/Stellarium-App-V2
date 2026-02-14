using System;
using System.Xml.Serialization;

namespace AstroDB.Models
{

    [Serializable] 
    public class Star
    {
        public string Name { get; set; }
        public string Constellation { get; set; } // сузір'я
        public double Magnitude { get; set; } // зоряна величина
        public double Distance { get; set; } // відстань
        public string RightAscension { get; set; } // пряме сходження
        public string Declination { get; set; } // склонение
        public string Color { get; set; } // колір зірки

        public Star()
        {
            Name = "";
            Constellation = "";
            Magnitude = 0;
            Distance = 0;
            RightAscension = "";
            Declination = "";
            Color = "Білий";
        }
    }
}