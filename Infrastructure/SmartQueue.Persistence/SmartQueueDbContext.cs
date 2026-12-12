using Microsoft.EntityFrameworkCore;
using SmartQueue.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartQueue.Persistence
{
    public class SmartQueueDbContext : DbContext
    {
        public SmartQueueDbContext(DbContextOptions<SmartQueueDbContext> options)
           : base(options)
        {
        }

        public DbSet<QueueTicket> QueueTickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<QueueTicket>(entity =>
            {
                entity.ToTable("QueueTickets");
                entity.HasKey(x => x.Id);

                entity.Property(x => x.CustomerName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(x => x.Status)
                    .IsRequired();

                entity.Property(x => x.CreatedAt)
                    .IsRequired();

                entity.HasIndex(x => new { x.Status, x.CreatedAt, x.Id });
            });
        }
    }
}
