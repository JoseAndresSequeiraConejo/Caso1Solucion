using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Web;

namespace CodeFirstApproach.Models.Conventions
{
    public class EmailConvention : Convention
    {
        public EmailConvention()
        {
            Properties<string>()
                .Where(p => p.Name == "Email")
                .Configure(c =>
                {
                    c.IsUnicode(false); // varchar
                    c.HasMaxLength(256);
                });
        }
    }
}