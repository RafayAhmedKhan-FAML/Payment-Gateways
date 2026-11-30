using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace PaymentGateways.Infrastructure.Services
{
    // Dapper binds strings as VARCHAR2 and sets Size = -1 for strings over 4000 chars, which the Oracle
    // driver rejects ("Specified argument was out of the range of valid values").
    // Use this for large text such as base64 files going into CLOB columns.
    public class OracleClobParameter : SqlMapper.ICustomQueryParameter
    {
        private readonly string? _value;

        public OracleClobParameter(string? value)
        {
            _value = value;
        }

        public void AddParameter(IDbCommand command, string name)
        {
            var parameter = new OracleParameter(name, OracleDbType.Clob)
            {
                Value = string.IsNullOrEmpty(_value) ? DBNull.Value : _value
            };
            command.Parameters.Add(parameter);
        }
    }
}
