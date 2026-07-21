using System;
using System.Collections.Generic;
using API_SessionCinco.Models;
using Microsoft.EntityFrameworkCore;

namespace API_SessionCinco.Data;

public partial class dbSessionEntities : DbContext
{
    public dbSessionEntities()
    {
    }

    public dbSessionEntities(DbContextOptions<dbSessionEntities> options)
        : base(options)
    {
    }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Orders__C3905BCFCFA7A9CE");

            entity.Property(e => e.CurrentStatus)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OrderNumber)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<OrderStatusHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PK__OrderSta__4D7B4ABDB4B37553");

            entity.ToTable("OrderStatusHistory");

            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Timestamp).HasColumnType("datetime");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderStatusHistories)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_OrderStatusHistory_Orders");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
