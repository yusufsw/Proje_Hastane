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
    public partial class FormSekreterDetay : Form
    {
        public FormSekreterDetay()
        {
            InitializeComponent();
        }
        public string TCsekreter;

        sqlbaglantisi bgl = new sqlbaglantisi();
        private void FormSekreterDetay_Load(object sender, EventArgs e)
        {
            labelTC.Text = TCsekreter;
            //ad soyad cekme
            SqlCommand komut1  = new SqlCommand("Select SekreterAdSoyad From Table_Sekreter Where SekreterTC = @p1",bgl.baglanti());
            komut1.Parameters.AddWithValue("@p1", labelTC.Text);            
            SqlDataReader dr1 = komut1.ExecuteReader();
            if(dr1.Read())
            {
                labelAdSoyad.Text = dr1["SekreterAdSoyad"].ToString();
            }
            bgl.baglanti().Close();

            //brans cekme Close yapmaya gerek yok otomatik yapiyor kendisi 
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter("Select BransId,BransAd From Table_Branslar", bgl.baglanti());
            da1.Fill(dt1);
            dataGridView1.DataSource = dt1;

            //Doktor cekme datagrid'e
            DataTable dt2 = new DataTable();
            SqlDataAdapter da2 = new SqlDataAdapter("Select (DoktorAd + ' ' + DoktorSoyad) as 'Doktorlar', DoktorBrans From Table_Doktorlar", bgl.baglanti());
            da2.Fill(dt2);
            dataGridView2.DataSource = dt2;

            //Brans'i combobox'a aktarma
            SqlCommand komut2 = new SqlCommand("Select BransAd From Table_Branslar", bgl.baglanti());
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read())
            {
                comboBoxBrans.Items.Add(dr2["BransAd"].ToString());
            }
        }

        private void buttonKaydet_Click(object sender, EventArgs e)
        {
            SqlCommand komutKaydet = new SqlCommand("Insert into Table_Randevular (RandevuTarih, RandevuSaat, RandevuBrans, RandevuDoktor) values(@r1,@r2,@r3,@r4)", bgl.baglanti());
            komutKaydet.Parameters.AddWithValue("@r1",maskedTarih.Text);
            komutKaydet.Parameters.AddWithValue("@r2",maskedSaat.Text);
            komutKaydet.Parameters.AddWithValue("@r3",comboBoxBrans.Text);
            komutKaydet.Parameters.AddWithValue("@r4",comboBoxDoktor.Text);
            komutKaydet.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Randevu Olusturuldu");

        }

        private void comboBoxBrans_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Doktorlari Brans'a gore combobox'a ekleme
            comboBoxDoktor.Items.Clear();

            SqlCommand komut3 = new SqlCommand("Select (DoktorAd +' '+ DoktorSoyad) as Doktorlar From Table_Doktorlar Where DoktorBrans = @p1", bgl.baglanti());
            komut3.Parameters.AddWithValue("@p1", comboBoxBrans.Text);
            SqlDataReader dr3 = komut3.ExecuteReader();
            while (dr3.Read())
            {
                comboBoxDoktor.Items.Add(dr3["Doktorlar"].ToString());
            }
            bgl.baglanti().Close();
        }

        private void buttonDuyuruOlustur_Click(object sender, EventArgs e)
        {
            SqlCommand komut4 = new SqlCommand("Insert into Table_Duyurular (Duyuru) values (@duyuru)", bgl.baglanti());
            komut4.Parameters.AddWithValue("@duyuru", richTextDuyuru.Text);
            komut4.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Duyuru olusturuldu");
        }

        private void buttonDoktorPanel_Click(object sender, EventArgs e)
        {
            FormDoktorPaneli drp = new FormDoktorPaneli();
            drp.Show();

        }

        private void buttonBransPanel_Click(object sender, EventArgs e)
        {
            FormBrans fr = new FormBrans();
            fr.Show();
        }

        private void buttonListe_Click(object sender, EventArgs e)
        {
            FormRandevuListesi fr = new FormRandevuListesi();
            fr.Show();
        }

        private void buttonDuyurular_Click(object sender, EventArgs e)
        {
            FormDuyurular frd = new FormDuyurular();
            frd.Show();
        }
    }
}
