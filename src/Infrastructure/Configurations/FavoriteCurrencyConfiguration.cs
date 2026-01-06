using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PSM.Services.Currency.Domain.Entities;

namespace PSM.Services.Currency.Infrastructure.Configurations
{
  
    public class FavoriteCurrencyConfiguration : IEntityTypeConfiguration<FavoriteCurrency>
    {
        public void Configure(EntityTypeBuilder<FavoriteCurrency> builder)
        {
            builder.ToTable("FavoriteCurrencies");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId)
                .IsRequired()
                .HasMaxLength(100);

            // رابطه با Currency
            builder.HasOne(x => x.Currency)
                .WithMany() // اگر Currency مجموعه Favorites ندارد
                .HasForeignKey(x => x.CurrencyId)
                .OnDelete(DeleteBehavior.Cascade);

            // اگر می‌خواهی کاربر نتونه یک Currency رو دوبار Favorite کنه
           // builder.HasIndex(x => new { x.UserId, x.CurrencyId }).IsUnique();
        }
    }

}
