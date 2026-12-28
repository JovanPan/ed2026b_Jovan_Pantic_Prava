using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace ed2026b_Jovan_Pantic
{
    internal class konekcija
    {
        static public SqlConnection povezi()
        {
            string CS = "Data Source=DESKTOP-QADRNIP\\SQLEXPRESS; Initial Catalog=BazaOsoba;Integrated Security=True";
            SqlConnection veza = new SqlConnection(CS);
            return veza;
        }
    }
}