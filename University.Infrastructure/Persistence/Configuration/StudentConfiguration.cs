
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using University.Core.Entities;


namespace University.Infrastructure.Persistence.Configuration
{
    

    namespace YourProject.Infrastructure.Persistence.Configurations
    {
        public class StudentConfiguration : IEntityTypeConfiguration<Student>
        {
            public void Configure(EntityTypeBuilder<Student> builder)
            {
                builder.HasKey(s => s.Id);

                builder.Property(s => s.EnrollmentNumber)
                       .IsRequired()
                       .HasMaxLength(20);

                builder.HasMany(s => s.Enrollments)
                       .WithOne(e => e.Student)
                       .HasForeignKey(e => e.StudentId);
            }
        }
    }

}
