using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDA_APT_Project.Repositories
{
    public abstract class BaseRepository
    {
        private const string DefaultDsn = @"Data Source=.\SQLEXPRESS;Initial Catalog=DB_1;Integrated Security=True;Encrypt=False";

        // Set the BOOKSTORE_DB environment variable to use another server or database
        public static readonly string DSN = Environment.GetEnvironmentVariable("BOOKSTORE_DB") ?? DefaultDsn;

        public SqlConnection _connection;

        public BaseRepository(SqlConnection connection)
        {
            _connection = connection;
        }
    }
}
