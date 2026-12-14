using DeveloperStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeveloperStore.Infra.Data.Configurations;

internal class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("carts");

        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.HasKey(x => x.Id);

        builder.Property(p => p.CustomerId)
            .IsRequired();

        builder.HasIndex(p => p.CustomerId);

        builder.Property(p => p.CreateDate)
            .IsRequired();

    }
}
