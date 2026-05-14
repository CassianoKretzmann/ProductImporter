using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ProductImporter.Application.Converters
{
    public class CustomDecimalConverter : DecimalConverter
    {
        private static readonly Regex OnlyDecimalsRegex = new(@"[^0-9,.]", RegexOptions.Compiled);

        public override object ConvertFromString(string? text, IReaderRow row, MemberMapData memberMapData)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0m;
            }

            // Try to parse directly with en-US culture, which is common for CSVs and allows both dot and comma as decimal separators
            if (decimal.TryParse(text, NumberStyles.Currency, CultureInfo.GetCultureInfo("en-US"), out var result))
            {
                return result;
            }

            // Clean the text by removing all non-numeric characters except for dots and commas, then try parsing again
            var cleanedText = OnlyDecimalsRegex.Replace(text, "");

            if (decimal.TryParse(cleanedText, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }

            return 0m;
        }
    }
}
