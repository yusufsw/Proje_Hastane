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
    public partial class FormBilgiDuzenle : Form
    {
        public FormBilgiDuzenle()
        {
            InitializeComponent();
        }
        public string TCno;
        sqlbaglantisi bgl = new sqlbaglantisi();
        private void FormBilgiDuzenle_Load(object sender, EventArgs e)
        {
            maskedTC.Text = TCno;

            //bilgileri getir
            SqlCommand komut = new SqlCommand("Select HastaAd, HastaSoyad, HastaTelefon, HastaSifre, HastaCinsiyet From Table_Hastalar Where HastaTC = '"+maskedTC.Text +"'", bgl.baglanti());
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                textAd.Text = dr["HastaAd"].ToString();
                textSoyad.Text = dr["HastaSoyad"].ToString();
                maskedTelefon.Text = dr["HastaTelefon"].ToString();
                textSifre.Text = dr["HastaSifre"].ToString();
                comboCinsiyet.Text = dr["HastaCinsiyet"].ToString();
            }
            bgl.baglanti().Close();

        }

        private void buttonBilgiGuncelle_Click(object sender, EventArgs e)
        {
            // update sorgusu
            SqlCommand komut2 = new SqlCommand("Update Table_Hastalar set HastaAd=@p1, HastaSoyad=@p2, HastaTelefon=@p3, HastaSifre=@p4, HastaCinsiyet=@p5 Where HastaTC=@p6", bgl.baglanti());
            komut2.Parameters.AddWithValue("@p1",textAd.Text);
            komut2.Parameters.AddWithValue("@p2", textSoyad.Text);
            komut2.Parameters.AddWithValue("@p3", maskedTelefon.Text);
            komut2.Parameters.AddWithValue("@p4", textSifre.Text);
            komut2.Parameters.AddWithValue("@p5", comboCinsiyet.Text);
            komut2.Parameters.AddWithValue("@p6", maskedTC.Text);
            komut2.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Bilgileriniz Guncellendi","Bilgi",MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
    }
}
