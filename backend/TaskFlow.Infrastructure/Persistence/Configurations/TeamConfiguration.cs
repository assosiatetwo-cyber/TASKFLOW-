using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Organizations;
using TaskFlow.Domain.Teams;

namespace TaskFlow.Infrastructure.Persistence.Configurations;

public sealed class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.ToTable("Teams");
        builder.HasKey(team => team.Id);

        builder.Property(team => team.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(team => team.Description)
            .HasMaxLength(1000);

        builder.Property(team => team.CreatedAt).IsRequired();

        builder.HasIndex(team => new { team.OrganizationId, team.Name });

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(team => team.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
