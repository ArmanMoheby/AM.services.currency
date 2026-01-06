using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using PSM.Services.Currency.Domain.Entities;

namespace PSM.Services.Currency.Infrastructure.Configurations;
public class CurrencyRateConfiguration : IEntityTypeConfiguration<CurrencyRate>
{
    public void Configure(EntityTypeBuilder<CurrencyRate> builder)
    {
        builder.ToTable("CurrencyRates");

        builder.Property(x => x.LivePrice).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Change).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Low).HasMaxLength(50).IsRequired();
        builder.Property(x => x.High).HasMaxLength(50).IsRequired();
        builder.Property(x => x.DateFa).HasMaxLength(20);
        builder.Property(x => x.LastExecutedDateTime).IsRequired();

        builder.HasOne(x => x.Currency)
            .WithMany(x => x.Rates)
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Cascade);


 
    }
}
