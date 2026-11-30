using System.Text.RegularExpressions;

namespace PaymentGateways.Infrastructure
{
    public static class Logger
    {
        private static readonly object _fileLock = new object();

        public static void WriteLogInText(string user, string? Ip, string payload, string requestName, string response = "")
        {
            string logDir = @"D:\AppLogs\PaymentGateways";
            string baseFileName = "LogFile " + DateTime.Now.ToString("dd-MMM-yyyy");
            string filePath = Path.Combine(logDir, baseFileName + ".xls");

            lock (_fileLock)
            {
                try
                {
                    if (!Directory.Exists(logDir))
                    {
                        Directory.CreateDirectory(logDir);
                    }

                    filePath = GetAvailableFilePath(filePath, logDir, baseFileName);
                    bool fileExists = File.Exists(filePath);

                    string MaskSensitiveData(string input)
                    {
                        if (string.IsNullOrEmpty(input)) return input;

                        input = Regex.Replace(input, @"\""password\""\s*:\s*\""[^\""]*\""", "\"password\":\"******\"", RegexOptions.IgnoreCase);
                        input = Regex.Replace(
                            input,
                            @"""(?:JVBERi[^""]*|/9j/[^""]*|iVBORw0KGgo[^""]*|UEsDB[^""]*)""",
                            "\"[Base64 Content Excluded]\""
                        );

                        return input;
                    }

                    payload = MaskSensitiveData(payload);
                    response = MaskSensitiveData(response);

                    using (StreamWriter writer = new StreamWriter(filePath, true, System.Text.Encoding.UTF8))
                    {
                        if (!fileExists)
                        {
                            writer.WriteLine("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns=\"http://www.w3.org/TR/REC-html40\">");
                            writer.WriteLine("<head>");
                            writer.WriteLine("<style>");
                            writer.WriteLine(".th-style { font-weight: bold; text-align: center; background-color: #FFFF00; padding: 12px; border: 1px solid #CCCCCC; }");
                            writer.WriteLine(".td-style { vertical-align: middle; text-align: left; padding: 10px 15px; border: 1px solid #CCCCCC; white-space: pre-wrap; }");
                            writer.WriteLine("</style>");
                            writer.WriteLine("</head>");
                            writer.WriteLine("<body>");
                            writer.WriteLine("<table border='1'>");

                            writer.WriteLine("<tr>");
                            writer.WriteLine("<th class='th-style' style='width:180px;'>Timestamp</th>");
                            writer.WriteLine("<th class='th-style' style='width:150px;'>User</th>");
                            writer.WriteLine("<th class='th-style' style='width:170px;'>Ip Address</th>");
                            writer.WriteLine("<th class='th-style' style='width:350px;'>Request Name</th>");
                            writer.WriteLine("<th class='th-style' style='width:350px;'>Payload</th>"); 
                            writer.WriteLine("<th class='th-style' style='width:500px;'>Response</th>"); 
                            writer.WriteLine("</tr>");
                        }

                        string timestamp = DateTime.Now.ToString("hh:mm:ss tt");
                        string safeUser = System.Web.HttpUtility.HtmlEncode(user);
                        string safeIp = System.Web.HttpUtility.HtmlEncode(Ip ?? "null");
                        string safeRequestName = System.Web.HttpUtility.HtmlEncode(requestName);
                        string safePayload = System.Web.HttpUtility.HtmlEncode(payload);
                        string safeResponse = System.Web.HttpUtility.HtmlEncode(response);

                        writer.WriteLine("<tr>");
                        writer.WriteLine($"<td class='td-style'>{timestamp}</td>");
                        writer.WriteLine($"<td class='td-style'>{safeUser}</td>");
                        writer.WriteLine($"<td class='td-style'>{safeIp}</td>");
                        writer.WriteLine($"<td class='td-style'>{safeRequestName}</td>");
                        writer.WriteLine($"<td class='td-style'>{safePayload}</td>");
                        writer.WriteLine($"<td class='td-style'>{safeResponse}</td>");
                        writer.WriteLine("</tr>");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Logging failed: " + ex.Message);
                }
            }
        }
        private static string GetAvailableFilePath(string originalPath, string directory, string baseFileName)
        {
            if (!File.Exists(originalPath)) return originalPath;

            try
            {
                using (FileStream stream = File.Open(originalPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    stream.Close();
                }
            }
            catch (IOException)
            {
                return Path.Combine(directory, baseFileName + "_Backup.xls");
            }

            return originalPath;
        }

    }
}
