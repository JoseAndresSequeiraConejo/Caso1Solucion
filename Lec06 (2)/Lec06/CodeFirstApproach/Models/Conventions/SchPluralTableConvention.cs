using System.Data.Entity.Design.PluralizationServices;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace CodeFirstApproach.Models.Conventions
{
    public class SchPluralTableConvention : Convention
    {
        private readonly string _schema;
        public SchPluralTableConvention(string schema = "SCH") 
        {
            _schema = schema;
            var pluralizer = PluralizationService.CreateService(System.Globalization.CultureInfo.GetCultureInfo("en-US"));

            this.Types().Configure(c =>
            {
                var plural = pluralizer.Pluralize(c.ClrType.Name);
                c.ToTable(plural, _schema);
            });
        }
    }
}