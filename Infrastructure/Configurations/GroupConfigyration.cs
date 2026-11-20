using System.Text.RegularExpressions;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class GroupConfigyration : IEntityTypeConfiguration<Groups>
{
    public void Configure(EntityTypeBuilder<Groups> builder)
    {
        builder.ToTable("Groupes");
        builder.HasKey(x => x.GroupsId);
        builder.Property(x => x.GroupName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.CourseId).ValueGeneratedOnAdd();
        builder.Property(x => x.MentorId).ValueGeneratedOnAdd();
        builder.Property(x => x.StartDate);
        builder.Property(x => x.EndDate);

        builder.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId)
        .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Mentor).WithMany().HasForeignKey(x => x.Mentor)
        .OnDelete(DeleteBehavior.Restrict);
    }

}
