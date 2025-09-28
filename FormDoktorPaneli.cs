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
    public partial class FormDoktorPaneli : Form
    {
        public FormDoktorPaneli()
        {
            InitializeComponent();
        }

        sqlbaglantisi bgl = new sqlbaglantisi();

        private void FormDoktorPaneli_Load(object sender, EventArgs e)
        {
            //Doktor cekme datagrid'e
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter("Select * From Table_Doktorlar", bgl.baglanti());
            da1.Fill(dt1);
            dataGridView1.DataSource = dt1;
            
            //Branslari combobox'a aktarma
            SqlCommand komut2 = new SqlCommand("Select BransAd From Table_Branslar", bgl.baglanti());
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read())
            {
                comboBoxBrans.Items.Add(dr2["BransAd"].ToString());
            }

        }

        private void buttonEkle_Click(object sender, EventArgs e)
        {
            //doktor ekle
            SqlCommand komut = new SqlCommand("Insert into Table_Doktorlar (DoktorAd, DoktorSoyad, DoktorBrans, DoktorTC, DoktorSifre) values (@p1,@p2,@p3,@p4,@p5)",bgl.baglanti());
            komut.Parameters.AddWithValue("@p1",textBoxAd.Text);
            komut.Parameters.AddWithValue("@p2",textBoxSoyad.Text);
            komut.Parameters.AddWithValue("@p3",comboBoxBrans.Text);
            komut.Parameters.AddWithValue("@p4",maskedTC.Text);
            komut.Parameters.AddWithValue("@p5",textBoxSifre.Text);
            komut.ExecuteNonQuery();
            MessageBox.Show("Doktor Eklendi");

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //secileni textbox'lara aktarma
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            textBoxAd.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            textBoxSoyad.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            comboBoxBrans.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            maskedTC.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            textBoxSifre.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();

        }

        private void buttonSil_Click(object sender, EventArgs e)
        {
            //doktor silme
            SqlCommand komutSil = new SqlCommand("Delete From Table_Doktorlar Where DoktorTC = @p1",bgl.baglanti());
            komutSil.Parameters.AddWithValue("@p1", maskedTC.Text);
            komutSil.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Silme islemi gerceklesti");
        }

        private void buttonGuncelle_Click(object sender, EventArgs e)
        {
            //Doktor Guncelleme
            SqlCommand komutGuncelle = new SqlCommand("Update Table_Doktorlar set DoktorAd=@d1, DoktorSoyad=@d2, DoktorBrans=@d3, DoktorSifre=@d5 Where DoktorTC = @d4", bgl.baglanti());
            komutGuncelle.Parameters.AddWithValue("@d1", textBoxAd.Text);
            komutGuncelle.Parameters.AddWithValue("@d2", textBoxSoyad.Text);
            komutGuncelle.Parameters.AddWithValue("@d3", comboBoxBrans.Text);
            komutGuncelle.Parameters.AddWithValue("@d4", maskedTC.Text);
            komutGuncelle.Parameters.AddWithValue("@d5", textBoxSifre.Text);
            komutGuncelle.ExecuteNonQuery();
            bgl.baglanti().Close(); 
            MessageBox.Show("Guncelleme islemi gerceklesti");
        }
    }
}
