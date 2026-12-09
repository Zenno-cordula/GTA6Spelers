using System;
using System.Collections.Generic;
using System.Text;

namespace GTA6Spelers
{
    internal class Missie
    {
        //properties
        public int Beloning { get; set; }
        public string Missienaam { get; set; }
        public int Speeltijd { get; set; }

        //constructor
        public Missie(string missienaam, int speeltijd, int beloning)
        {
            Missienaam = missienaam;
            Speeltijd = speeltijd;
            Beloning = beloning;
        }

        //methodes
        public override string ToString()
        {
            return $"{Missienaam} ({Speeltijd})";
        }

        public string LangeOfKorteMissie()
        {
            string resultaat;
            if (Speeltijd >= 25)
            {
                resultaat = "Lang";
            }
            else
            {
                resultaat = "Kort";
            }
            return resultaat;
        }


    }
}
