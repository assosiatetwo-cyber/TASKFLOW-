using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Tasks;
using TaskFlow.Infrastructure.Identity;

namespace TaskFlow.Infrastructure.Persistence.Configurations;

public sealed class TaskActivityConfiguration : IEntityTypeConfiguration<TaskActivity>
{
    public void Configure(EntityTypeBuilder<TaskActivity> builder)
    {
        builder.ToTable("TaskActivities");
        builder.HasKey(activity => activity.Id);

        builder.Property(activity => activity.Action)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(activity => activity.Details).HasMaxLength(4000);
        builder.Property(activity => activity.CreatedAt).IsRequired();

        builder.HasIndex(activity => new { activity.TaskId, activity.CreatedAt });

        builder.HasOne<TaskItem>()
            .WithMany()
            .HasForeignKey(activity => activity.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(activity => activity.ActorUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
