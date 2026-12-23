using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Tasks;

namespace TaskFlow.Infrastructure.Persistence.Configurations;

public sealed class SubtaskConfiguration : IEntityTypeConfiguration<Subtask>
{
    public void Configure(EntityTypeBuilder<Subtask> builder)
    {
        builder.ToTable("Subtasks");
        builder.HasKey(subtask => subtask.Id);

        builder.Property(subtask => subtask.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(subtask => subtask.IsCompleted).IsRequired();
        builder.Property(subtask => subtask.Position).IsRequired();
        builder.Property(subtask => subtask.CreatedAt).IsRequired();

        builder.HasIndex(subtask => new { subtask.TaskId, subtask.Position });

        builder.HasOne<TaskItem>()
            .WithMany()
            .HasForeignKey(subtask => subtask.TaskId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
