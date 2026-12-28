using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ed2026b_Jovan_Pantic
{
    public partial class Form1 : Form
    {
        int br_red;
        DataTable podaci;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            podaci = new DataTable();

            using (SqlConnection veza = konekcija.povezi())
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM osoba", veza);
                adapter.Fill(podaci);
            }

            br_red = 0;
            prikaz();
        }

        private void prikaz()
        {
            if (podaci.Rows.Count == 0)
            {
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                textBox7.Text = "";
                textBox8.Text = "";
            }
            else
            {
                textBox1.Text = podaci.Rows[br_red]["id"].ToString();
                textBox2.Text = podaci.Rows[br_red]["ime"].ToString();
                textBox3.Text = podaci.Rows[br_red]["prezime"].ToString();
                textBox4.Text = podaci.Rows[br_red]["adresa"].ToString();
                textBox5.Text = podaci.Rows[br_red]["jmbg"].ToString();
                textBox6.Text = podaci.Rows[br_red]["email"].ToString();
                textBox7.Text = podaci.Rows[br_red]["pass"].ToString();
                textBox8.Text = podaci.Rows[br_red]["uloga"].ToString();
            }

            if (br_red == 0)
            {
                btnPrev.Enabled = false;
                btnFirst.Enabled = false;
            }
            else
            {
                btnPrev.Enabled = true;
                btnFirst.Enabled = true;
            }

            if (br_red >= podaci.Rows.Count - 1)
            {
                btnNext.Enabled = false;
                btnLast.Enabled = false;
            }
            else
            {
                btnNext.Enabled = true;
                btnLast.Enabled = true;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            br_red++;
            prikaz();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            br_red--;
            prikaz();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            br_red = 0;
            prikaz();
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            if (podaci.Rows.Count > 0)
            {
                br_red = podaci.Rows.Count - 1;
                prikaz();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string naredba = "INSERT INTO osoba (ime, prezime, adresa, jmbg, email, pass, uloga) VALUES (@ime, @prezime, @adresa, @jmbg, @email, @pass, @uloga)";

            using (SqlConnection veza = konekcija.povezi())
            {
                using (SqlCommand komanda = new SqlCommand(naredba, veza))
                {
                    komanda.Parameters.AddWithValue("@ime", textBox2.Text.Trim());
                    komanda.Parameters.AddWithValue("@prezime", textBox3.Text.Trim());
                    komanda.Parameters.AddWithValue("@adresa", textBox4.Text.Trim());
                    komanda.Parameters.AddWithValue("@jmbg", textBox5.Text.Trim());
                    komanda.Parameters.AddWithValue("@email", textBox6.Text.Trim());
                    komanda.Parameters.AddWithValue("@pass", textBox7.Text.Trim());

                    int ulogaVal = 0;
                    int.TryParse(textBox8.Text.Trim(), out ulogaVal);
                    komanda.Parameters.AddWithValue("@uloga", ulogaVal);

                    veza.Open();
                    komanda.ExecuteNonQuery();
                }

                podaci.Clear();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM osoba", veza);
                adapter.Fill(podaci);
            }

            br_red = podaci.Rows.Count - 1;
            prikaz();
            MessageBox.Show("Uspešno sačuvana nova osoba!");
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Izaberite zapis za brisanje.");
                return;
            }

            string naredba = "DELETE FROM osoba WHERE id = @id";

            using (SqlConnection veza = konekcija.povezi())
            {
                using (SqlCommand komanda = new SqlCommand(naredba, veza))
                {
                    komanda.Parameters.AddWithValue("@id", int.Parse(textBox1.Text));
                    veza.Open();
                    komanda.ExecuteNonQuery();
                }

                podaci.Clear();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM osoba", veza);
                adapter.Fill(podaci);
            }

            if (br_red >= podaci.Rows.Count && br_red > 0)
            {
                br_red--;
            }
            prikaz();
            MessageBox.Show("Zapis je obrisan!");
        }

        private void btnUpd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Izaberite zapis za izmenu.");
                return;
            }

            string naredba = "UPDATE osoba SET ime = @ime, prezime = @prezime, adresa = @adresa, jmbg = @jmbg, email = @email, pass = @pass, uloga = @uloga WHERE id = @id";

            using (SqlConnection veza = konekcija.povezi())
            {
                using (SqlCommand komanda = new SqlCommand(naredba, veza))
                {
                    komanda.Parameters.AddWithValue("@ime", textBox2.Text.Trim());
                    komanda.Parameters.AddWithValue("@prezime", textBox3.Text.Trim());
                    komanda.Parameters.AddWithValue("@adresa", textBox4.Text.Trim());
                    komanda.Parameters.AddWithValue("@jmbg", textBox5.Text.Trim());
                    komanda.Parameters.AddWithValue("@email", textBox6.Text.Trim());
                    komanda.Parameters.AddWithValue("@pass", textBox7.Text.Trim());

                    int ulogaVal = 0;
                    int.TryParse(textBox8.Text.Trim(), out ulogaVal);
                    komanda.Parameters.AddWithValue("@uloga", ulogaVal);
                    komanda.Parameters.AddWithValue("@id", int.Parse(textBox1.Text));

                    veza.Open();
                    komanda.ExecuteNonQuery();
                }

                podaci.Clear();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM osoba", veza);
                adapter.Fill(podaci);
            }

            prikaz();
            MessageBox.Show("Update urađen!");
        }
    }
}