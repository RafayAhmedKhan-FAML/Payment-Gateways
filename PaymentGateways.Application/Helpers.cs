using PaymentGateways.Domain;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Security;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace PaymentGateways.Application
{
    public static class Helpers
    {
        public static bool IsValidCnicFormat(string cnic)
        {
            var regex = new Regex(@"^\d{5}-\d{7}-\d{1}$");
            return regex.IsMatch(cnic);
        }


        public static DateTime ParseTransactionDate(string? dateStr)
        {
            if (string.IsNullOrWhiteSpace(dateStr))
                return DateTime.MinValue;

            string cleanDate = dateStr.Trim();

            if (DateTime.TryParseExact(cleanDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var parsedDate))
            {
                return parsedDate;
            }

            var parts = cleanDate.Split(' ')[0].Split('/');
            if (parts.Length == 3 &&
                int.TryParse(parts[0], out int day) &&
                int.TryParse(parts[1], out int month) &&
                int.TryParse(parts[2], out int year))
            {
                return new DateTime(year, month, day);
            }

            return DateTime.MinValue;
        }

        public static decimal ToDecimalSafe(this XElement element)
        {
            var value = element?.Value?.Trim();
            return decimal.TryParse(value, out var result) ? result : 0m;
        }

        public static string EnsureDotExtension(string? extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
                return string.Empty;

            extension = extension.Trim();

            return extension.StartsWith(".") ? extension : $".{extension}";
        }

        public static string FormatDateToIso(string? inputDate)
        {
            return FormatDateToIso(inputDate, null);
        }

        public static string FormatDateToIso(string? inputDate, string? inputTime)
        {
            if (string.IsNullOrWhiteSpace(inputDate))
                return DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss");

            string datePart = inputDate.Trim();

            if (string.IsNullOrWhiteSpace(inputTime))
            {
                string[] singleDateFormats = new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" };
                if (DateTime.TryParseExact(datePart, singleDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                {
                    return dt.ToString("yyyy-MM-ddTHH:mm:ss");
                }
                return inputDate;
            }

            string rawCombined = $"{datePart} {inputTime.Trim()}";
            string[] combinedFormats = new[]
                        {
                        "dd/MM/yyyy HH:mm:ss",
                        "d/M/yyyy HH:mm:ss",
                        "yyyy-MM-dd HH:mm:ss",
                        "dd/MM/yyyy H:m:s",
                        "d/M/yyyy H:m:s"
                        };

            if (DateTime.TryParseExact(rawCombined, combinedFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime combinedDt))
            {
                return combinedDt.ToString("yyyy-MM-ddTHH:mm:ss");
            }

            if (DateTime.TryParseExact(datePart, new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fallbackDt))
            {
                return fallbackDt.ToString("yyyy-MM-ddTHH:mm:ss");
            }

            return inputDate;
        }

        public static string FormatCNIC(string? cnic)
        {
            if (string.IsNullOrWhiteSpace(cnic))
                return string.Empty;

            string cleanCNIC = cnic.Replace("-", "").Trim();

            if (cleanCNIC.Length == 13)
            {
                return $"{cleanCNIC.Substring(0, 5)}-{cleanCNIC.Substring(5, 7)}-{cleanCNIC.Substring(12, 1)}";
            }

            return cnic;
        }

        public static byte[] ProtectPdf(byte[] sourceBytes, string userPassword)
        {

            using (MemoryStream msInput = new MemoryStream(sourceBytes))
            using (MemoryStream msOutput = new MemoryStream())
            {
                PdfDocument document = PdfReader.Open(msInput, PdfDocumentOpenMode.Modify);

                PdfSecuritySettings securitySettings = document.SecuritySettings;

                securitySettings.UserPassword = userPassword;
                securitySettings.OwnerPassword = "Holl@nd0989";
                securitySettings.PermitPrint = true;
                securitySettings.PermitFullQualityPrint = true;
                securitySettings.PermitExtractContent = true;

                document.Save(msOutput);
                return msOutput.ToArray();
            }
        }


        public static string SimplifyDob(string dob)
        {
            if (string.IsNullOrWhiteSpace(dob))
                return string.Empty;

            string[] formats = new[]
            {
            "M/d/yyyy h:mm:ss tt",
            "M/d/yyyy hh:mm:ss tt",
            "MM/dd/yyyy hh:mm:ss tt",
            "M/d/yyyy",
            "MM/dd/yyyy"
        };

            if (DateTime.TryParseExact(dob, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
            {
                return parsedDate.ToString("ddMMyyyy");
            }

            if (DateTime.TryParse(dob, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                return parsedDate.ToString("ddMMyyyy");
            }

            return string.Empty;
        }
        public static string FormatCellNumber(string? cellNo)
        {
            if (string.IsNullOrWhiteSpace(cellNo))
                return string.Empty;

            string digitsOnly = new string(cellNo.Where(char.IsDigit).ToArray());

            if (digitsOnly.StartsWith("0092"))
            {
                digitsOnly = digitsOnly.Substring(2);
            }

            if (digitsOnly.StartsWith("9203"))
            {
                digitsOnly = "92" + digitsOnly.Substring(3);
            }
            else if (digitsOnly.StartsWith("03"))
            {
                digitsOnly = "92" + digitsOnly.Substring(1);
            }
            else if (digitsOnly.StartsWith("3") && digitsOnly.Length == 10)
            {
                digitsOnly = "92" + digitsOnly;
            }

            if (digitsOnly.Length == 12 && digitsOnly.StartsWith("923"))
            {
                return digitsOnly;
            }

            return digitsOnly.Length >= 10 && digitsOnly.Contains("3") ? digitsOnly : string.Empty;
        }

        public static string UnformatCnic(string cnic)
        {
            if (string.IsNullOrWhiteSpace(cnic))
                return string.Empty;

            return cnic.Replace("-", "").Trim();
        }

        public static string SanitizeExceptionMessage(Exception ex)
        {
            if (ex == null) return "An unexpected error occurred.";

            string fullError = ex.ToString();
            string msg = ex.Message ?? "";

            if (fullError.Contains("ObjectDisposedException") ||
                fullError.Contains("InvalidOperationException") ||
                fullError.Contains("TaskCanceledException") ||
                fullError.Contains("OperationCanceledException") ||
                fullError.Contains("IndexOutOfRangeException") ||
                fullError.Contains("CryptographicException") ||
                fullError.Contains("TokenValidationException") ||
                msg.Contains("disposed", StringComparison.OrdinalIgnoreCase) ||
                msg.Contains("encryption", StringComparison.OrdinalIgnoreCase) ||
                msg.Contains("decryption", StringComparison.OrdinalIgnoreCase) ||
                msg.Contains("sequence", StringComparison.OrdinalIgnoreCase))
            {
                return "An internal error occurred.";
            }

            // 1. Database & Infrastructure (Oracle, SQL, TNS)
            if (fullError.Contains("ORA-") || fullError.Contains("Oracle") || fullError.Contains("System.Data.OracleClient") || fullError.Contains("SqlException"))
            {
                return "Database service is currently unavailable.";
            }

            // 2. WCF / SOAP / Core Services
            if (fullError.Contains("System.ServiceModel") || fullError.Contains("EndpointNotFoundException") ||
                fullError.Contains("CommunicationException") || msg.Contains("soap", StringComparison.OrdinalIgnoreCase))
            {
                return "Core service is currently unavailable.";
            }

            // 3. Network & Timeouts
            if (fullError.Contains("TimeoutException") || fullError.Contains("HttpRequestException") ||
                msg.Contains("network-related", StringComparison.OrdinalIgnoreCase) || msg.Contains("timed out", StringComparison.OrdinalIgnoreCase))
            {
                return "Network connectivity issue or request timeout.";
            }

            // 4. Object Reference & Logical Nulls
            if (fullError.Contains("NullReferenceException") || fullError.Contains("ArgumentNullException"))
            {
                return "Resource not found.";
            }

            // 5. Security, Authentication & Unauthorized
            if (fullError.Contains("SecurityException") || fullError.Contains("UnauthorizedAccessException") ||
                fullError.Contains("IdentityModel") || msg.Contains("denied", StringComparison.OrdinalIgnoreCase))
            {
                return "Access denied or authentication failed.";
            }

            // 6. Data Format, Parsing & Type Casting
            if (fullError.Contains("System.Xml") || fullError.Contains("Newtonsoft.Json") ||
                fullError.Contains("System.Text.Json") || fullError.Contains("InvalidCastException") || fullError.Contains("FormatException"))
            {
                return "Data synchronization error. We are unable to process the source information.";
            }

            // 7. File System & Permissions
            if (fullError.Contains("System.IO") || msg.Contains("Could not find file") || msg.Contains("Access to the path", StringComparison.OrdinalIgnoreCase))
            {
                return "File processing error.";
            }

            // 8. Memory & Resources
            if (fullError.Contains("OutOfMemoryException") || fullError.Contains("StackOverflowException"))
            {
                return "System resources are temporarily exhausted. Please try again later.";
            }

            // Cleaning & Final Masking
            // IP Address pattern mask
            string ipPattern = @"\b\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\b";
            string sanitized = Regex.Replace(msg, ipPattern, "[RESTRICTED]");

            if (sanitized.Contains("at ") || sanitized.Contains("--- End of stack trace") ||
                sanitized.Contains("SourceCode") || sanitized.Length > 200)
            {
                return "An internal error occurred.";
            }

            return sanitized;
        }
    }
}
