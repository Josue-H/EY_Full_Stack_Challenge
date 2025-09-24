using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EY.Items.Domain.Entities;



namespace EY.Items.Infrastructure.Persistence
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Item> Items => Set<Item>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Item>(entity =>
            {
                entity.ToTable("Items"); 
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nombre)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.Descripcion)
                      .HasMaxLength(500);

                entity.Property(e => e.Precio)
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.FechaCreacion)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.ImagenUrl)
                      .HasMaxLength(255);

                entity.HasQueryFilter(i => !i.IsDeleted);
            });
        }
    }
}
