using CodeFirstApproach.Models.Conventions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Web;

namespace CodeFirstApproach.Models
{
    public class SchoolContext : DbContext
    {
        // La cadena de conexión "SchoolContext" se configurará en el archivo Web.config o App.config
        public SchoolContext() : base("name=SchoolContext")
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("SCH");

            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
            modelBuilder.Conventions.Add(new PluralizingTableNameConvention());

            modelBuilder.Conventions.Add(new SchPluralTableConvention("SCH"));

            modelBuilder.Conventions.Add(new DefaultVarcharConvention(defaultLength: 200));
            modelBuilder.Conventions.Add(new EmailConvention());

            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();

            base.OnModelCreating(modelBuilder);
        }

    }
}