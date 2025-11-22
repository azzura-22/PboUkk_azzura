using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PboUkk_azzura
{
    internal class Connection
    {
        private const string Connect = @"Data Source=mypcpro\sqlexpress;Initial Catalog=Sekolah;Integrated Security=True;TrustServerCertificate=True";

        public SqlConnection GetSqlConnection()
        {
            return new SqlConnection(Connect);
        }
    }
}
