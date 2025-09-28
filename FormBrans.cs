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
    public partial class FormBrans : Form
    {
        public FormBrans()
        {
            InitializeComponent();
        }

        sqlbaglantisi bgl = new sqlbaglantisi();
        private void FormBrans_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * From Table_Branslar",bgl.baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void buttonEkle_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("Insert into Table_Branslar (BransAd) values (@p1)",bgl.baglanti());
            cmd.Parameters.AddWithValue("@p1", textBoxAd.Text);
            cmd.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Brans eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void buttonSil_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("Delete From Table_Branslar Where BransId=@p1", bgl.baglanti());
            cmd.Parameters.AddWithValue("@p1",textBoxId.Text);
            cmd.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Silme islemi gerceklesti");
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            textBoxId.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            textBoxAd.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
        }

        private void buttonGuncelle_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("Update Table_Branslar Set BransAd=@p1 where BransId=@p2",bgl.baglanti());
            cmd.Parameters.AddWithValue("@p1", textBoxAd.Text);
            cmd.Parameters.AddWithValue("@p2", textBoxId.Text);
            cmd.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Guncelleme islemi gerceklesti");
        }
    }
}
