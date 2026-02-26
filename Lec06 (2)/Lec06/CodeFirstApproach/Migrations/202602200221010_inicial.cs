namespace CodeFirstApproach.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "SCH.Courses",
                c => new
                    {
                        CourseId = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 200, unicode: false),
                        Credits = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.CourseId);
            
            CreateTable(
                "SCH.Enrollments",
                c => new
                    {
                        EnrollmentId = c.Int(nullable: false, identity: true),
                        StudentId = c.Int(nullable: false),
                        CourseId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.EnrollmentId)
                .ForeignKey("SCH.Courses", t => t.CourseId)
                .ForeignKey("SCH.Students", t => t.StudentId)
                .Index(t => t.StudentId)
                .Index(t => t.CourseId);
            
            CreateTable(
                "SCH.Students",
                c => new
                    {
                        StudentId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 200, unicode: false),
                        Age = c.Int(nullable: false),
                        Email = c.String(maxLength: 256, unicode: false),
                    })
                .PrimaryKey(t => t.StudentId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("SCH.Enrollments", "StudentId", "SCH.Students");
            DropForeignKey("SCH.Enrollments", "CourseId", "SCH.Courses");
            DropIndex("SCH.Enrollments", new[] { "CourseId" });
            DropIndex("SCH.Enrollments", new[] { "StudentId" });
            DropTable("SCH.Students");
            DropTable("SCH.Enrollments");
            DropTable("SCH.Courses");
        }
    }
}
