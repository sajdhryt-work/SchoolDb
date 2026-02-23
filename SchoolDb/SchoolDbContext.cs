using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace SchoolDb
{
    internal class SchoolDbContext: DbContext
    {
        public SchoolDbContext() :base("Data Source=.;Initial Catalog=School;Integrated Security=True;Encrypt=False")
        {
            
        }

        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentLesson> StudentLessons { get; set; }


    }
}
