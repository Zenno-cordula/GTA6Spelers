using System;
using System.Collections.Generic;
using System.Text;

namespace GTA6Spelers
{
    internal class Speler
    {
		//velden
		private List<Missie> missies = new List<Missie>();

		//properties
		public List<Missie> Missies
		{
			get { return missies; }
		}

        public string Achternaam { get; set; }
        public string Voornaam { get; set; }
        public string Gamertag { get; set; }
        public string VolledigeNaam { get; }
        public int Id { get; set; }

        //constructors
        public Speler()
        {

        }
        public Speler(int id, string gamertag, string voornaam, string achternaam)
        {
            Id = id;
            Gamertag = gamertag;
            Voornaam = voornaam;
            Achternaam = achternaam;
        }

        //methodes
        public override string ToString()
        {
            return Gamertag;
        }

        public int AantalKorteMissies()
        {
            int resultaat;
            resultaat = AantalMissies() - AantalLangeMissies();
            return resultaat;
        }
        public int AantalLangeMissies()
        {
            int resultaat;
            resultaat = AantalMissies() - AantalKorteMissies();
            return resultaat;
        }
        public int AantalMissies()
        {
            int resultaat;
            resultaat = AantalLangeMissies() + AantalKorteMissies();
            return resultaat;
        }

        public int TotaleBeloning()
        {
            int resultaat = 0;
            foreach (Missie item in missies)
            {
                resultaat = item.Beloning;
            }
            return resultaat;
        }

        public void VerwijderMissie(Missie missie)
        {
            missies.Remove(missie);
        }
        public void VoegMissieToe(Missie missie)
        {
            missies.Add(missie);
        }






    }
}
