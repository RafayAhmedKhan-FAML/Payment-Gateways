using System.ComponentModel;

namespace PaymentGateways.Domain
{
    public static class Enums
    {
        public static class ResponseCode
        {
            public const string SUCCESS = "00";
            public const string FAILURE = "01";
            public const string VALIDATION_ERROR = "02";
            public const string EXCEPTION = "500";
            public const string UNAUTHORIZED = "401";
            public const string TOO_MANY_REQUESTS = "429";
        }
        public static class CustomerStatus
        {
            public const string ACTIVE = "ACTIVE";
            public const string PENDING = "PENDING";
            public const string BLOCKED = "BLOCKED";
        }

        public static class ApplicationChannel
        {
            public const string WHATSAPP = "WHATSAPP";
            public const string RAASTP2P = "RAAST";
            public const string DIRECTFN = "DFN";
            public const string EASYPAISA = "EASYPAISA";
        }

        public static class AccountType
        {
            public const string SARMAYAKARI = "Sarmayakari CIS";
            public const string SAHULAT_SARMAYAKARI = "Sahulat Sarmayakari CIS";
            public const string SARMAYAKARI_VPS = "Sarmayakari VPS";
            public const string SAHULAT_SARMAYAKARI_VPS = "Sahulat Sarmayakari VPS";
            public const string SEHL_SARMAYAKARI = "Sehl Sarmayakari CIS";
            public const string SEHL_SARMAYAKARI_VPS = "Sehl Sarmayakari VPS";
            public const string RDA = "RDA CIS";
            public const string RDAVPS = "RDA VPS";
        }

        public static class OutputTypeId
        {
            public const int BASE64 = 1;
            public const int FILE = 2;
        }

        public static class Environment
        {
            public const string PRODUCTION = "PRODUCTION";
            public const string DEVELOPMENT = "DEVELOPMENT";
        }

        public static class UnitType
        {
            public const int INCOME = 5001;
            public const int GROWTH = 5004;
        }

        public static class TransactionNature
        {
            public const int PHYSICAL = 1;
            public const int ONLINE = 2;
        }

        public static class RedemptionTypeId
        {
            public const int PARTIAL = 3;
            public const int FULL = 4;
        }

        public static class PaymentMethod
        {
            public const int CHEQUE = 1;
            public const int ELECTRONIC_TRANSFER = 2;
            public const int KUICK_PAY = 3;
            public const int RTGS = 4;
            public const int IBFT = 5;
            public const int OTHER = 6;
            public const int BANK_DRAFT = 6;
            public const int BANK_TRANSFER = 7;
            public const int CASH = 7;
        }

        public static readonly Dictionary<string, string> DesignationMap = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Manager", "1" },
            { "Director", "2" },
            { "Officer", "93" }
        };

        public static readonly Dictionary<string, int> CountryCodeMap = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Pakistan", 862 },
            { "Bahrain", 855 },
            { "Kuwait", 856 },
            { "UNITED ARAB EMIRATES", 858 },
            { "UAE", 858 },
            { "Qatar", 859 },
            { "SAUDI ARABIA", 860 },
            { "Sri Lanka", 861 },
            { "Afghanistan", 863 },
            { "Belgium", 864 },
            { "Canada", 865 },
            { "Egypt", 866 },
            { "Spain", 868 },
            { "UNITED KINGDOM", 871 },
            { "UK", 871 },
            { "INDIA", 872 },
            { "Oman", 876 },
            { "Philippines", 877 },
            { "United States", 884 },
            { "USA", 884 },
            { "Germany", 963 },
            { "Turkey", 901 },
            { "Other", 0 }
        };



        public static int GetCountryCode(string? countryName, int defaultCode = 862)
        {
            if (string.IsNullOrWhiteSpace(countryName)) return defaultCode;

            foreach (var kvp in CountryCodeMap)
            {
                if (countryName.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
                    return kvp.Value;
            }

            return defaultCode;
        }

        public static string GetDesignationId(string? designationName, string defaultId = "")
        {
            if (string.IsNullOrWhiteSpace(designationName)) return defaultId;

            if (DesignationMap.TryGetValue(designationName.Trim(), out var id))
                return id;

            return defaultId;
        }
    }

    public static class EmlaakEnums
    {
        public enum AgeBracket
        {
            EighteenToThirty = 5,
            ThirtyOneToForty = 4,
            FortyOneToFifty = 3,
            FiftyOneToSixty = 2,
            SixtyPlus = 1
        }

        public enum MonthlyIncomeSaveRatio
        {
            Below10Percent = 1,
            TenToTwentyPercent = 2,
            TwentyOneToThirtyPercent = 3,
            ThirtyOneToFortyPercent = 4,
            Above41Percent = 5
        }

        public enum InvestmentObjective
        {
            CapitalProtected = 0,
            IncomeOriented = 1,
            IncomePlusGrowth = 2,
            GrowthFocused = 3
        }

        public enum InvestmentMatterKnowledge
        {
            NoKnowledgeAtAll = 0,
            LimitedKnowledge = 1,
            AverageKnowledge = 2,
            ModerateKnowledge = 3,
            StrongKnowledge = 4
        }

        public enum HorizonOfInvestment
        {
            LessThan6Months = 0,
            LessThan1Year = 1,
            LessThan2Years = 2,
            Between3To5Years = 3,
            Over5Years = 4
        }
        public enum NoOfDependents
        {
            Above60 = 1,
            FiftyOneToSixty = 2,
            FourToSeven = 3,
            AboveSeven = 4
        }

        public enum Education
        {
            TenYears = 10,
            TwelveYears = 12,
            FourteenYears = 14,
            SixteenYears = 16,
            EighteenYears = 18
        }
    }

    public static class DfnEnums
    {
        public enum RiskAppetite
        {
            VeryLow = 1,
            Low = 2,
            Medium = 3,
            Moderate = 4,
            High = 5,
            VeryHigh = 6
        }

        public enum CustomerRiskLevel
        {
            High = 3,
            Low = 2,
        }

        public enum InvestmentObjective
        {
            CapitalPreservation = 1,          // Capital Preservation
            CapitalPreservationAndIncome = 2, // Capital Preservation & Income
            IncomeAndLongTermGrowth = 3,      // Income and Long Term Growth
            CapitalGrowth = 4                 // Capital Growth
        }

        public enum InvestmentHorizon
        {
            ShortTerm = 1,            // Short Term (Less than 1 year)
            MediumTerm = 2,           // Medium Term (1 to 5 Years)
            MediumToLongTerm = 3,     // Medium to Long Term (5 to 10 Years)
            LongTerm = 4              // Long Term (More Than 10 Years)
        }

        public enum InvestmentKnowledge
        {
            Limited = 1,   // Limited
            Good = 2,      // Good
            Extensive = 3  // Extensive
        }

        public enum AgeRange
        {
            Above60 = 1,   // Above 60
            FiftyOneToSixty = 2, // 51-60
            FortyOneToFifty = 3, // 41-50
            BelowForty = 4 // 40 below
        }
        public enum NoOfDependents
        {
            Zero = 1,
            BelowFour = 2,
            FourToSeven = 3,
            AboveSeven = 4
        }
        public enum Qualification
        {
            Professional = 1,
            UnderGraduate = 2,
            MatriculationOrBelow = 3,
            Other = 4,
            Graduate = 5,
            PostGraduate = 6,
            NA = 7,
            Intermediate = 8,
            Doctorate = 9
        }
    }
}
