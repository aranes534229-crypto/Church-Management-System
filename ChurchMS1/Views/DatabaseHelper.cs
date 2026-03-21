using Microsoft.Data.SqlClient;
using System;
using System.Configuration;

public class DatabaseHelper
{
    private static readonly string connectionString =
        Environment.GetEnvironmentVariable("CHURCHMS_CONNECTIONSTRING")
        ?? ConfigurationManager.ConnectionStrings["ChurchDB"].ConnectionString;

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }
}
