using System.Data;
using Microsoft.Data.SqlClient;

namespace RestoranAdisyon.Data
{
    public class VeriTabani
    {
        private readonly string baglantiDizesi =
            @"Server=.\SQLEXPRESS;Database=AdisyonDB;Trusted_Connection=True;TrustServerCertificate=True";

        public DataTable ExecuteQuery(string sql, params SqlParameter[] parametreler)
        {
            using var baglanti = new SqlConnection(baglantiDizesi);
            using var komut = new SqlCommand(sql, baglanti);
            komut.Parameters.AddRange(parametreler);
            using var adaptor = new SqlDataAdapter(komut);
            var tablo = new DataTable();
            adaptor.Fill(tablo);
            return tablo;
        }

        public int ExecuteNonQuery(string sql, params SqlParameter[] parametreler)
        {
            using var baglanti = new SqlConnection(baglantiDizesi);
            using var komut = new SqlCommand(sql, baglanti);
            komut.Parameters.AddRange(parametreler);
            baglanti.Open();
            return komut.ExecuteNonQuery();
        }
    }
}