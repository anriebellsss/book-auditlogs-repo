using Books.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Books.Infrastructure.Persistence.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(b => b.PublishedDate)
               .IsRequired();

        builder
           .HasMany(x => x.BookAuthors)
           .WithOne(x => x.Book)
           .HasForeignKey(x => x.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(x => x.Authors);

        //builder.HasMany(b => b.AuditLogs)
        //    .WithOne(al => al.Book)
        //    .HasForeignKey(al => al.BookId)
        //    .OnDelete(DeleteBehavior.NoAction);
    }
}