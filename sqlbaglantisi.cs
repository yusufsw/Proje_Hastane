using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;

namespace Proje_Hastane
{
    internal class sqlbaglantisi
    {
        public SqlConnection baglanti()
        {
            string cs = ConfigurationManager.ConnectionStrings["HastaneDB"].ConnectionString;
            SqlConnection baglan = new SqlConnection(cs);
            baglan.Open();
            return baglan;
        }


    }
}
