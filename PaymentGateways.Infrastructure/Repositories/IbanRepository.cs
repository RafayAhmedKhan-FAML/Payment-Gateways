using Dapper;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using PaymentGateways.Application;
using PaymentGateways.Application.DTOs;
using PaymentGateways.Application.Interfaces;
using PaymentGateways.Domain;
using PaymentGateways.Domain.Models;
using System.Configuration;
using System.Data;
using RaastIbanRequest = PaymentGateways.Application.DTOs.RaastIbanRequest;

namespace PaymentGateways.Infrastructure.Services
{
    public class IbanRepository : IIbanRepository
    {
        private readonly string _connectionString;
        public IbanRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("CS")!;
        }
        private IDbConnection CreateConnection() => new OracleConnection(_connectionString);

        public async Task<FetchedTitleDto> CheckIban(TitleFetchDto request)
        {
            using var connection = CreateConnection();

            string query = @"SELECT CNIC, IBAN, TITLE FROM RAAST_IBAN_TITLE WHERE CNIC = :Cnic AND IBAN = :Iban";
            var data = await connection.QueryFirstOrDefaultAsync<FetchedTitleDto>(query, new { Cnic = request.Cnic, Iban = request.Iban });
            return data;
        }
        public async Task SaveIban(RaastIbanTitle record)
        {
            const string sql = @"
                                 MERGE INTO RAAST_IBAN_TITLE t
                                 USING (SELECT :Cnic           AS CNIC,
                                               :Iban           AS IBAN,
                                               :Title          AS TITLE,
                                               :PairingStatus  AS PAIRING_STATUS
                                        FROM DUAL) s
                                 ON (t.CNIC = s.CNIC AND t.IBAN = s.IBAN)
                                 WHEN MATCHED THEN
                                     UPDATE SET t.TITLE          = s.TITLE,
                                                t.PAIRING_STATUS = s.PAIRING_STATUS,
                                                t.UPDATED_AT     = SYSTIMESTAMP
                                 WHEN NOT MATCHED THEN
                                     INSERT (CNIC, IBAN, TITLE, PAIRING_STATUS, CREATED_AT, UPDATED_AT)
                                     VALUES (s.CNIC, s.IBAN, s.TITLE, s.PAIRING_STATUS, SYSTIMESTAMP, SYSTIMESTAMP)";

            using var connection = CreateConnection();
            await connection.ExecuteAsync(sql, new
            {
                record.Cnic,
                record.Iban,
                record.Title,
                record.PairingStatus
            });
        }

        public async Task<RaastIbanRequest?> GetIbanRequest(string cnic, string iban)
        {
            const string sql = @"
            SELECT REQUEST_ID           AS RequestId,
                   SHORT_CODE           AS ShortCode,
                   CNIC                 AS Cnic,
                   IBAN                 AS Iban,
                   IBAN_TITLE           AS IbanTitle,
                   PAIRING_STATUS       AS PairingStatus,
                   VERIFY_STATUS        AS VerifyStatus,
                   VERIFY_STATUS_DESC   AS VerifyStatusDesc,
                   VERIFY_STATUS_DT     AS VerifyStatusDt,
                   VERIFY_ATTEMPTS      AS VerifyAttempts,
                   LAST_RESPONSE_CODE   AS LastResponseCode,
                   LAST_RESPONSE_DETAIL AS LastResponseDetail
            FROM RAAST_IBAN_REQUEST
            WHERE CNIC = :Cnic
              AND IBAN = :Iban";

            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<RaastIbanRequest>(
                sql, new { Cnic = cnic, Iban = iban });
        }

        public async Task UpsertIbanRequest(RaastIbanRequest row)
        {
            const string sql = @"
            MERGE INTO RAAST_IBAN_REQUEST t
            USING (SELECT :RequestId          AS REQUEST_ID,
                          :ShortCode          AS SHORT_CODE,
                          :Cnic               AS CNIC,
                          :Iban               AS IBAN,
                          :IbanTitle          AS IBAN_TITLE,
                          :PairingStatus      AS PAIRING_STATUS,
                          :LastResponseCode   AS LAST_RESPONSE_CODE,
                          :LastResponseDetail AS LAST_RESPONSE_DETAIL
                   FROM DUAL) s
            ON (t.CNIC = s.CNIC AND t.IBAN = s.IBAN)
            WHEN MATCHED THEN
                UPDATE SET t.IBAN_TITLE           = s.IBAN_TITLE,
                           t.LAST_RESPONSE_CODE   = s.LAST_RESPONSE_CODE,
                           t.LAST_RESPONSE_DETAIL = s.LAST_RESPONSE_DETAIL
            WHEN NOT MATCHED THEN
                INSERT (REQUEST_ID, SHORT_CODE, CNIC, IBAN, IBAN_TITLE, PAIRING_STATUS,
                        LAST_RESPONSE_CODE, LAST_RESPONSE_DETAIL)
                VALUES (s.REQUEST_ID, s.SHORT_CODE, s.CNIC, s.IBAN, s.IBAN_TITLE, s.PAIRING_STATUS,
                        s.LAST_RESPONSE_CODE, s.LAST_RESPONSE_DETAIL)";

            try
            {
                using var connection = CreateConnection();
                await connection.ExecuteAsync(sql, new
                {
                    row.RequestId,
                    row.ShortCode,
                    row.Cnic,
                    row.Iban,
                    row.IbanTitle,
                    row.PairingStatus,
                    row.LastResponseCode,
                    row.LastResponseDetail
                });
            }
            catch (OracleException ex) when (ex.Number == 1)
            {

            }
        }

        public async Task<RaastIbanRequest?> GetByRequestId(string requestId)
        {
            const string sql = @"
                                SELECT REQUEST_ID AS RequestId, SHORT_CODE AS ShortCode, CNIC AS Cnic, IBAN AS Iban,
                                       IBAN_TITLE AS IbanTitle, PAIRING_STATUS AS PairingStatus,
                                       VERIFY_STATUS AS VerifyStatus, VERIFY_STATUS_DESC AS VerifyStatusDesc,
                                       VERIFY_STATUS_DT AS VerifyStatusDt, VERIFY_ATTEMPTS AS VerifyAttempts,
                                       LAST_RESPONSE_CODE AS LastResponseCode, LAST_RESPONSE_DETAIL AS LastResponseDetail
                                FROM RAAST_IBAN_REQUEST
                                WHERE REQUEST_ID = :RequestId";

            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<RaastIbanRequest>(sql, new { RequestId = requestId });
        }

        public async Task<List<string>> GetPendingRequestIds()
        {
            const string sql = @"
                                SELECT REQUEST_ID
                                FROM RAAST_IBAN_REQUEST
                                WHERE PAIRING_STATUS = 'PENDING'";

            using var connection = CreateConnection();
            return (await connection.QueryAsync<string>(sql)).ToList();
        }

        public async Task UpdateVerifyStatus(string requestId, string status, string? desc, DateTime? statusDt,
                                             string? finalPairingStatus, string? code, string? detail)
        {
            const string sql = @"
                                UPDATE RAAST_IBAN_REQUEST
                                SET VERIFY_STATUS        = :Status,
                                    VERIFY_STATUS_DESC   = :Description,
                                    VERIFY_STATUS_DT     = :StatusDt,
                                    VERIFY_CHECKED_AT    = SYSTIMESTAMP,
                                    VERIFY_ATTEMPTS      = VERIFY_ATTEMPTS + 1,
                                    PAIRING_STATUS       = NVL(:FinalPairingStatus, PAIRING_STATUS),
                                    LAST_RESPONSE_CODE   = :Code,
                                    LAST_RESPONSE_DETAIL = :Detail
                                WHERE REQUEST_ID = :RequestId";

            using var connection = CreateConnection();
            await connection.ExecuteAsync(sql, new
            {
                Status = status,
                Description = desc,
                StatusDt = statusDt,
                FinalPairingStatus = finalPairingStatus,
                Code = code,
                Detail = detail,
                RequestId = requestId
            });
        }

        public async Task RecordVerifyFailure(string requestId, string? code, string? detail)
        {
            const string sql = @"
                                UPDATE RAAST_IBAN_REQUEST
                                SET VERIFY_CHECKED_AT    = SYSTIMESTAMP,
                                    VERIFY_ATTEMPTS      = VERIFY_ATTEMPTS + 1,
                                    LAST_RESPONSE_CODE   = :Code,
                                    LAST_RESPONSE_DETAIL = :Detail
                                WHERE REQUEST_ID = :RequestId";

            using var connection = CreateConnection();
            await connection.ExecuteAsync(sql, new { Code = code, Detail = detail, RequestId = requestId });
        }

        public async Task<List<string>> GetPendingRequestIds(int maxAttempts)
        {
            const string sql = @"
                                SELECT REQUEST_ID
                                FROM RAAST_IBAN_REQUEST
                                WHERE PAIRING_STATUS = 'PENDING'
                                  AND VERIFY_ATTEMPTS < :MaxAttempts
                                ORDER BY VERIFY_CHECKED_AT NULLS FIRST";

            using var connection = CreateConnection();
            return (await connection.QueryAsync<string>(sql, new { MaxAttempts = maxAttempts })).ToList();
        }
    }
}

