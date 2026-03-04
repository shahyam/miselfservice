using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace SemanticLayer.Data;

public class YesNoBooleanConverter : DefaultTypeConverter
{
    public override object? ConvertFromString(string? text, IReaderRow row, MemberMapData memberMapData)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var normalized = text.Trim().ToLowerInvariant();
        return normalized switch
        {
            "yes" or "y" or "true" or "1" => true,
            "no" or "n" or "false" or "0" => false,
            _ => throw new TypeConverterException(this, memberMapData, text, row.Context, "Invalid boolean value")
        };
    }
}
