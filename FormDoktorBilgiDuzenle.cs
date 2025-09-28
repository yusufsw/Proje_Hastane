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
    public partial class FormDoktorBilgiDuzenle : Form
    {
        public FormDoktorBilgiDuzenle()
        {
            InitializeComponent();
        }
        public string doktorTCC;
        sqlbaglantisi bgl = new sqlbaglantisi();
        private void FormDoktorBilgiDuzenle_Load(object sender, EventArgs e)
        {
            maskedTC.Text = doktorTCC;
            //branslari combobox'a getirme
            SqlCommand komut2 = new SqlCommand("Select BransAd From Table_Branslar", bgl.baglanti());
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read())
            {
                comboBrans.Items.Add(dr2["BransAd"]);
            }
            bgl.baglanti().Close();

            //bilgileri getirme onceki formdan
            SqlCommand komut1 = new SqlCommand("Select * From Table_Doktorlar Where DoktorTC=@p1",bgl.baglanti());
            komut1.Parameters.AddWithValue("@p1",maskedTC.Text);
            SqlDataReader dr1 = komut1.ExecuteReader();
            if (dr1.Read())
            {
                textAd.Text = dr1["DoktorAd"].ToString();
                textSoyad.Text = dr1["DoktorSoyad"].ToString();
                comboBrans.SelectedItem = dr1["DoktorBrans"].ToString();
                textSifre.Text = dr1["DoktorSifre"].ToString();
            }
            bgl.baglanti().Close();

        }

        private void buttonBilgiGuncelle_Click(object sender, EventArgs e)
        {
            SqlCommand komut1 = new SqlCommand("Update Table_Doktorlar Set DoktorAd=@p1,DoktorSoyad=@p2,DoktorBrans=@p3,DoktorSifre=@p4 Where DoktorTC = @p5", bgl.baglanti());
            komut1.Parameters.AddWithValue("@p1",textAd.Text);
            komut1.Parameters.AddWithValue("@p2",textSoyad.Text);
            komut1.Parameters.AddWithValue("@p3",comboBrans.Text);
            komut1.Parameters.AddWithValue("@p4",textSifre.Text);
            komut1.Parameters.AddWithValue("@p5", maskedTC.Text);
            komut1.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Guncelleme islemi gerceklesti");
        }
    }
}
