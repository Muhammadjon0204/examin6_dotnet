using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class StockAdjustmentConfiguration : IEntityTypeConfiguration<StockAdjustment>
{
    public void Configure(EntityTypeBuilder<StockAdjustment> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.AdjustmentAmount).IsRequired();
        builder.Property(x => x.Reason).HasMaxLength(255);
        
        builder.HasOne(x => x.Product)
            .WithMany(p => p.StockAdjustments)
            .HasForeignKey(x => x.ProductId);
    }
}