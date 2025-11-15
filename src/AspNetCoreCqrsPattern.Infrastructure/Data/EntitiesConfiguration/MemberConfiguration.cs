using AspNetCoreCqrsPattern.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AspNetCoreCqrsPattern.Infrastructure.Data.EntitiesConfiguration;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members");
        builder.HasKey(member => member.Id);
        builder.Property(member => member.Id);
        builder.Property(member => member.FirstName).IsRequired().HasMaxLength(50);
        builder.Property(member => member.LastName).IsRequired().HasMaxLength(50);
        builder.Property(member => member.Email).IsRequired().HasMaxLength(256);
        builder.Property(member => member.Gender);
        builder.Property(member => member.CreatedAt).IsRequired().HasColumnType("datetime2");
        builder.Property(member => member.UpdatedAt).IsRequired(false).HasColumnType("datetime2");
    }
}