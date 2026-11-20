using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class StudentGroupConfiguration : IEntityTypeConfiguration<StudentGroup>
{
    public void Configure(EntityTypeBuilder<StudentGroup> builder)
    {
        builder.ToTable("StudentGroups");
        builder.HasKey(x => x.StudentGroupId);
        builder.Property(x => x.StudentGroupId).ValueGeneratedOnAdd();
        builder.Property(x => x.GroupId).ValueGeneratedOnAdd();
        builder.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId)
        .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Groups).WithMany().HasForeignKey(x => x.GroupId)
        .OnDelete(DeleteBehavior.Restrict);
    }

}
