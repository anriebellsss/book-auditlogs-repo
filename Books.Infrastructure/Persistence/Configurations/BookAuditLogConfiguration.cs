using Books.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Books.Infrastructure.Persistence.Configurations;

public class BookAuditLogConfiguration : IEntityTypeConfiguration<BookAuditLog>
{
    public void Configure(EntityTypeBuilder<BookAuditLog> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Description)
               .IsRequired()
               .HasMaxLength(500);

        builder.Property(b => b.ChangedDate)
               .IsRequired();

        builder.Ignore(al => al.Book);

        builder.HasOne(b => b.Book)
               .WithMany()
               .HasForeignKey(b => b.BookId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
