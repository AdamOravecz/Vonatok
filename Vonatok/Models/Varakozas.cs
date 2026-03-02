using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vonatok.Models
{
    internal class Varakozas
    {
        public Varakozas(string vonal, string allomas, string erkezoirany, string induloirany, int varakozasIdo)
        {
            Vonal = vonal;
            Allomas = allomas;
            Erkezoirany = erkezoirany;
            Induloirany = induloirany;
            VarakozasIdo = varakozasIdo;
        }

        public Varakozas(string sor)
        {
            string[] temp = sor.Split("\t");
            Vonal = temp[0];
            Allomas = temp[1];
            Erkezoirany = temp[2];
            Induloirany = temp[3];
            VarakozasIdo = int.Parse(temp[4]);
        }
        public Varakozas()
        {
        }
        [JsonPropertyName("vonal")]
        public string Vonal { get; set; }

        [JsonPropertyName("allomas")]
        public string Allomas { get; set; }

        [JsonPropertyName("erkezoirany")]
        public string Erkezoirany { get; set; }

        [JsonPropertyName("inudloirany")]
        public string Induloirany { get; set; }

        [JsonPropertyName("keses")]
        public int VarakozasIdo { get; set; }

        public override string ToString()
        {
            return $"Vonal: {Vonal} Állomás: {Allomas} \n Érkező: {Erkezoirany} \n Induló: {Induloirany} \n Maximális várakozási idő: {VarakozasIdo} perc";
        }

    }
}
