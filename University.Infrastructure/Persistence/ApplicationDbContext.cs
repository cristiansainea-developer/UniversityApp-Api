using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using University.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace University.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }


        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Professor> Professors { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<StudentEnrollment> StudentEnrollments { get; set; }
     
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>().ToTable("Students");
            modelBuilder.Entity<Professor>().ToTable("Professors");
            modelBuilder.Entity<Subject>().ToTable("Subjects");
            modelBuilder.Entity<StudentEnrollment>().ToTable("StudentEnrollments");
            modelBuilder.Entity<User>().ToTable("Users");

            modelBuilder.Entity<Professor>()
       .HasMany(p => p.Subjects)
       .WithMany(s => s.Professors)
       .UsingEntity(j => j.ToTable("ProfessorSubjects")); 
            //modelBuilder.Entity<ProfessorSubject>().ToTable("ProfessorSubjects");



            // ===== Users =====
            //modelBuilder.Entity<User>()
            //    .HasIndex(u => u.Email)
            //    .IsUnique();

            //modelBuilder.Entity<User>()
            //    .Property(u => u.Role)
            //    .HasDefaultValue("Student");

            //modelBuilder.Entity<User>()
            //    .Property(u => u.CreatedAt)
            //    .HasDefaultValueSql("SYSDATETIME()");

            //// ===== Students =====
            //modelBuilder.Entity<Student>()
            //    .HasOne(s => s.User)
            //    .WithOne(u => u.Student)
            //    .HasForeignKey<Student>(s => s.UserId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //modelBuilder.Entity<Student>()
            //    .HasIndex(s => s.UserId)
            //    .IsUnique();

            //modelBuilder.Entity<Student>()
            //    .Property(s => s.CreatedAt)
            //    .HasDefaultValueSql("SYSDATETIME()");

            //// ===== Professors =====
            //// Reemplaza la configuración MANY-TO-MANY Professor <-> Subject por la correcta
            //// Corrige el uso de WithMany para que apunte a la colección correcta en Subject

            //// ===== MANY-TO-MANY Professor <-> Subject =====
            //modelBuilder.Entity<Professor>()
            //    .HasMany(p => p.ProfessorSubjects)
            //    .WithOne(ps => ps.Professor)
            //    .HasForeignKey(ps => ps.ProfessorId);

            //modelBuilder.Entity<Subject>()
            //    .HasMany(s => s.ProfessorSubjects)
            //    .WithOne(ps => ps.Subject)
            //    .HasForeignKey(ps => ps.SubjectId);

            //modelBuilder.Entity<ProfessorSubject>()
            //    .HasKey(ps => new { ps.ProfessorId, ps.SubjectId });


            //// ===== Subjects =====
            //modelBuilder.Entity<Subject>()
            //    .HasIndex(s => s.Code)
            //    .IsUnique();

            //modelBuilder.Entity<Subject>()
            //    .Property(s => s.Credits)
            //    .HasDefaultValue(3);

            //// ===== StudentEnrollments =====
            //modelBuilder.Entity<StudentEnrollment>()
            //    .HasOne(se => se.Student)
            //    .WithMany(s => s.Enrollments)
            //    .HasForeignKey(se => se.StudentId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //modelBuilder.Entity<StudentEnrollment>()
            //    .HasOne(se => se.Subject)
            //    .WithMany(s => s.Enrollments)
            //    .HasForeignKey(se => se.SubjectId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //modelBuilder.Entity<StudentEnrollment>()
            //    .HasIndex(se => new { se.StudentId, se.SubjectId })
            //    .IsUnique();

            //modelBuilder.Entity<StudentEnrollment>()
            //    .Property(se => se.EnrolledAt)
            //    .HasDefaultValueSql("SYSDATETIME()");

            //modelBuilder.Entity<StudentEnrollment>(entity =>
            //{
            //    entity.HasKey(se => se.Id);

            //    entity.HasOne(se => se.Student)
            //          .WithMany(s => s.Enrollments)
            //          .HasForeignKey(se => se.StudentId);

            //    entity.HasOne(se => se.Subject)
            //          .WithMany()
            //          .HasForeignKey(se => se.SubjectId);


            //});

        }
    }
}
