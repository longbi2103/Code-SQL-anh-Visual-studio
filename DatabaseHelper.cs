using System;
using System.Configuration;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;



namespace Register_and_Login_Function
{
    public class DatabaseHelper
    {
        private readonly string connStr;

        public DatabaseHelper()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            connStr = configuration.GetConnectionString("UserManagementSystem");
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connStr);
        }
    }
}
