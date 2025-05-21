using MCM_Core.Data.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace MCM_Core.Data
{

    public class MCM_DBContext : DbContext
    {
        public DbSet<Class> Classes => Set<Class>();
        public DbSet<ClassDay> ClassDays => Set<ClassDay>();
        public DbSet<Session> Sessions => Set<Session>();
        public DbSet<Teacher> Teacher => Set<Teacher>();
        public DbSet<Note> Note => Set<Note>();


        public MCM_DBContext(DbContextOptions<MCM_DBContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ClassDay>()
                .HasIndex(cd => new { cd.ClassID, cd.DayOfWeek, cd.StartTime })
                .IsUnique();
        }

    }
}
