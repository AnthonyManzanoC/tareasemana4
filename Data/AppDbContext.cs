
using Microsoft.EntityFrameworkCore;
using SolarOps.Web.Models;
using System;
using System.Linq;

namespace SolarOps.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Asset> Assets => Set<Asset>();
        public DbSet<SensorReading> SensorReadings => Set<SensorReading>();
        public DbSet<Technician> Technicians => Set<Technician>();
        public DbSet<MaintenanceRule> MaintenanceRules => Set<MaintenanceRule>();
        public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Asset>()
                .HasMany(a => a.Readings)
                .WithOne(r => r.Asset!)
                .HasForeignKey(r => r.AssetId);

            modelBuilder.Entity<Asset>()
                .HasMany(a => a.WorkOrders)
                .WithOne(w => w.Asset!)
                .HasForeignKey(w => w.AssetId);

            modelBuilder.Entity<Asset>()
                .HasMany(a => a.Rules)
                .WithOne(r => r.Asset!)
                .HasForeignKey(r => r.AssetId);

            modelBuilder.Entity<WorkOrder>()
                .HasOne(w => w.Technician)
                .WithMany(t => t.WorkOrders!)
                .HasForeignKey(w => w.TechnicianId);
        }

        public override int SaveChanges()
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.IsActive = true;
                }
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }

            var result = base.SaveChanges();

            // If sensor readings were modified, evaluate rules and possibly create WOs
            bool anyReadingChange = ChangeTracker.Entries<SensorReading>()
                .Any(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            if (anyReadingChange)
            {
                EvaluateRulesAndCreateWorkOrders();
                if (ChangeTracker.HasChanges())
                {
                    result += base.SaveChanges();
                }
            }

            return result;
        }

        private void EvaluateRulesAndCreateWorkOrders()
        {
            var changedReadings = ChangeTracker.Entries<SensorReading>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified)
                .Select(e => e.Entity)
                .ToList();

            foreach (var reading in changedReadings)
            {
                var rules = MaintenanceRules
                    .Where(r => r.AssetId == reading.AssetId && r.Metric == reading.Metric && r.AutoCreateWorkOrder)
                    .ToList();

                foreach (var rule in rules)
                {
                    bool triggered = rule.Comparison == ">" ? reading.Value > rule.Threshold
                                 : rule.Comparison == "<" ? reading.Value < rule.Threshold
                                 : false;

                    if (triggered)
                    {
                        // Avoid duplicate open WOs for same asset/metric
                        bool alreadyOpen = WorkOrders.Any(w =>
                            w.AssetId == reading.AssetId &&
                            w.Status != "Closed" &&
                            w.Title.Contains($"Auto WO: {reading.Metric}"));

                        if (!alreadyOpen)
                        {
                            string priority = "Medium";
                            var delta = Math.Abs(reading.Value - rule.Threshold);
                            if (delta >= 20) priority = "High";
                            else if (delta >= 10) priority = "Medium";
                            else priority = "Low";

                            WorkOrders.Add(new WorkOrder
                            {
                                AssetId = reading.AssetId,
                                Title = $"Auto WO: {reading.Metric} {rule.Comparison} {rule.Threshold} ({reading.Value}{reading.Unit})",
                                Status = "Open",
                                Priority = priority
                            });
                        }
                    }
                }
            }
        }
    }
}
