using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Web;

namespace CodeFirstApproach.Models.Conventions
{
    public class DefaultVarcharConvention : Convention
    {
        public DefaultVarcharConvention(int defaultLength = 200)
        {
            Properties<string>()
            .Where(p => p.Name != "Email") 
            .Configure(c =>
            {
                c.IsUnicode(false);        // varchar
                c.HasMaxLength(defaultLength);
            });
        }
    }
}