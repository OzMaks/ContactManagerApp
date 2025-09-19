using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using CsvHelper;

namespace ContactManagerApp.Utility
{
    public class BoolConverter : DefaultTypeConverter
    {
        public override object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;
            text = text.Trim().ToLower();
            return text == "true" || text == "1" || text == "yes";
        }
    }
}
