using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MesterEmberProjekt
{
    internal class Adatbazis
    {

        private string connectionString = "Server=localhost;Port=3306;Database=mesteremberekdb;Uid=root;Pwd=;";

        public List<Mesterember> Beolvasas()
        {
            List<Mesterember> mesteremberek = new List<Mesterember>();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MySqlCommand command = new MySqlCommand("SELECT * FROM mesteremberek", conn);
                    MySqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        string nev = reader.GetString("Nev");
                        int napiDij = reader.GetInt32("NapiDij");
                        string tipus = reader.GetString("Tipus");
                        if (tipus == "Burkoló")
                        {
                            Helyszin helyszin = (Helyszin)Enum.Parse(typeof(Helyszin), reader.GetString("Szakterulet"));
                            mesteremberek.Add(new Burkolo(nev, napiDij, helyszin));
                        }
                        else if (tipus == "VízvezetékSzerelő")
                        {
                            int tapasztalat = reader.GetInt32("TapasztalatEv");
                            mesteremberek.Add(new VizvezetekSzerelo(nev, napiDij, tapasztalat));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return mesteremberek;
        }

       public bool Modosit(string tipus, int nap, string nev)
        {
            bool sikeres = false;
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    if (tipus == "Burkoló")
                    {
                        MySqlCommand command = new MySqlCommand($"UPDATE mesteremberek SET Nap{nap.ToString()} = 0 WHERE Nev = @nev", conn);
                        command.Parameters.AddWithValue("@nev", nev);
                        command.ExecuteNonQuery();
                    }
                    else
                    {
                        if (nap != 1 || nap != 31)
                        {
                            MySqlCommand command = new MySqlCommand($"UPDATE mesteremberek SET Nap{nap.ToString()} = 0, Nap{nap - 1} = false, Nap{nap + 1} = false WHERE Nev = @nev", conn);
                            command.Parameters.AddWithValue("@nev", nev);
                            command.ExecuteNonQuery();
                        }
                    }
                    sikeres = true;
                }
            }
            catch (Exception ex)
            {
                sikeres = false;
                MessageBox.Show(ex.Message);
            }
            return sikeres;
        } 
    }
}
