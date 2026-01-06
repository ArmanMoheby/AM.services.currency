using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace PSM.Services.Currency.Infrastructure.Configurations;
public class CurrencyConfiguration : IEntityTypeConfiguration<Domain.Entities.Currency>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Currency> builder)
    {
        builder.ToTable("Currencies");

        builder.Property(x => x.Code).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Symbol).HasMaxLength(10);

        builder.HasIndex(x => x.Title).IsUnique();


        // Navigation
        builder.HasMany(x => x.Rates)
            .WithOne(x => x.Currency)
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Cascade); // یا Restrict
    }
}
