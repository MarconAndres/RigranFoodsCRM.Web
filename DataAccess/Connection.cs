using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using Microsoft.Data.SqlClient;

namespace DataAccess
{
    public class Connection
    {
        private readonly string _connectionString;
        public static string? ConnectionString { get; set; }

        public Connection()
        {
            if (string.IsNullOrWhiteSpace(ConnectionString))
            {
                throw new InvalidOperationException("Connection string is not set.");
            }
            _connectionString = ConnectionString;
        }

        public Connection(string connectionString)
        {
            _connectionString = connectionString;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
