using MySql.Data;
using MySql.Data.MySqlClient;
namespace GTA6Spelers
{
    public partial class Form1 : Form
    {
        MySqlConnection conn = new MySqlConnection();
        MySqlCommand cmd = new MySqlCommand();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //conn.ConnectionString = "server=localhost; user id=root; database=gta6;";
            //LaadSpelers();
            Speler speler1 = new Speler(1, "Hark", "Josh", "Peeters");
            Speler speler2 = new Speler(2, "Freddy", "Harry", "Jansens");
            Missie missie1 = new Missie("Vissen", 20, 10);
            Missie missie2 = new Missie("Kayaken", 10, 5);
            Missie missie3 = new Missie("Heist", 45, 200);
            Missie missie4 = new Missie("Casino spelen", 120, 200);
            speler1.VoegMissieToe(missie1);
            speler1.VoegMissieToe(missie2);
            speler2.VoegMissieToe(missie3);
            speler2.VoegMissieToe(missie4);


        }

        private void LaadSpelers()
        {
            conn.ConnectionString = "server=localhost; user id=root; database=gta6;";
            cmd.Connection = conn;
            cmd.CommandText = $"SELECT idSpeler, Gamertag, Voornaam, Achternaam FROM speler ORDER BY Gamertag;";

            conn.Open();
            MySqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Speler speler = new Speler();
            }
            conn.Close();
        }

        private void LaadMissies(Speler speler)
        {
            conn.ConnectionString = "server=localhost; user id=root; database=gta6;";
            cmd.Connection = conn;
            cmd.CommandText = $"SELECT Missienaam, Speeltijd, Beloning FROM missie WHERE speler_idSpeler = '{speler.Id}' ORDER BY idMissie;";

            conn.Open();
            MySqlDataReader dr = cmd.ExecuteReader();
        }

        private void lstSpelers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSpelers.SelectedItem != null)
            {
                ToonSpelerDetails();
            }
        }
        private void ToonSpelerDetails()
        {
            Speler speler = (Speler)lstSpelers.SelectedItem;
            lblSpelerDetails.Text = "";
            lblSpelerDetails.Text += speler.Gamertag;
            lblSpelerDetails.Text += speler.VolledigeNaam;
            lblSpelerDetails.Text += $"Aantal volbrachte missies: {speler.AantalMissies()}";
            lblSpelerDetails.Text += $"Lange missies: {speler.AantalLangeMissies()}";
            lblSpelerDetails.Text += $"Korte missies: {speler.AantalKorteMissies()}";
            lblSpelerDetails.Text += $"Totale beloning: ${speler.TotaleBeloning()}";
        }
        private void ToonMissiesInListbox()
        {
            lstMissies.Items.Clear();
            lblMissieDetails.Text = "";
            lstMissies.Items.Add();
        }

    }
}
