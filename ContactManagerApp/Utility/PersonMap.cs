using ContactManagerApp.Models;
using CsvHelper.Configuration;

namespace ContactManagerApp.Utility
{
    public sealed class PersonMap : ClassMap<Person>
    {
        public PersonMap()
        {
            Map(m => m.Name)
            .Name("Name")
            .TypeConverterOption.NullValues("")  
            .Validate(field => !string.IsNullOrWhiteSpace(field.Field));

            Map(m => m.DateOfBirth)
                .Name("DateOfBirth")
                .TypeConverterOption.Format("yyyy-MM-dd");

            Map(m => m.Married)
                .Name("Married")
                .TypeConverter<BoolConverter>();

            Map(m => m.Phone)
                .Name("Phone")
                .TypeConverterOption.NullValues("");

            Map(m => m.Salary)
                .Name("Salary")
                .Validate(field => decimal.TryParse(field.Field, out var val) && val >= 0);
        }
    }
}