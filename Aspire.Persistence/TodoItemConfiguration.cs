namespace Aspire.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// mapping EF du todo, vite fait bien fait
public sealed class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
{
    public void Configure(EntityTypeBuilder<TodoItem> builder)
    {
        builder.ToTable("T_TodoItems");
        builder.HasKey(todo => todo.Id);
        builder.Property(todo => todo.Title).IsRequired().HasMaxLength(200);
    }
}
