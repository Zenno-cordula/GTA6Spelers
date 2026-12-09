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
            conn.ConnectionString = "server=localhost; user id=root; database=gta6;";
            LaadSpelers();



        }

        private void LaadSpelers()
        {
            conn.ConnectionString = "server=localhost; user id=root; database=gta6;";
            cmd.Connection = conn;
            cmd.CommandText = $"SELECT idSpeler, Gamertag, Voornaam, Achternaam FROM speler ORDER BY Gamertag;";
            



        }








    }
}
