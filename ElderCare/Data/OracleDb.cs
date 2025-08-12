using System.Data;
using Oracle.ManagedDataAccess.Client;
using Microsoft.Extensions.Configuration;

public class OracleDb
{
    private readonly IConfiguration _config;
    public OracleDb(IConfiguration config)
    {
        _config = config;
    }

    public IDbConnection CreateConnection() =>
        new OracleConnection(_config.GetConnectionString("OracleDb"));
}
