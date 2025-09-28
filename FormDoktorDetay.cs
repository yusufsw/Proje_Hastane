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

namespace Proje_Hastane
{
    public partial class FormDoktorDetay : Form
    {
        public FormDoktorDetay()
        {
            InitializeComponent();
        }
        public string doktorTC;
        sqlbaglantisi bgl = new sqlbaglantisi();
        private void FormDoktorDetay_Load(object sender, EventArgs e)
        {
            labelTC.Text = doktorTC;
            //Doktor ad soyad cekme
            SqlCommand komut1 = new SqlCommand("Select (DoktorAd + ' ' +DoktorSoyad) as Doktor From Table_Doktorlar Where DoktorTC = @p1",bgl.baglanti());
            komut1.Parameters.AddWithValue("@p1",labelTC.Text);
            SqlDataReader dr1 = komut1.ExecuteReader();
            if (dr1.Read())
            {
                labelAdSoyad.Text = dr1["Doktor"].ToString();
            }
            bgl.baglanti().Close();

            //Randevu Listesini cekme
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * From Table_Randevular Where RandevuDoktor ='"+labelAdSoyad.Text+"'", bgl.baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void buttonGuncelle_Click(object sender, EventArgs e)
        {
            FormDoktorBilgiDuzenle frb = new FormDoktorBilgiDuzenle();
            frb.doktorTCC = labelTC.Text;
            frb.Show();
        }

        private void buttonDuyurular_Click(object sender, EventArgs e)
        {
            FormDuyurular frd = new FormDuyurular();
            frd.Show();
        }

        private void buttonCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            richTextSikayet.Text = dataGridView1.Rows[secilen].Cells["HastaSikayet"].Value.ToString();
        }
    }
}
