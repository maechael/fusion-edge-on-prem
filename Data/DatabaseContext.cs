using BlazorDesktopApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace BlazorDesktopApp.Data
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<PublishSchedule> PublishSchedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var dayOfWeekComparer = new ValueComparer<List<DayOfWeek>>(
                (c1, c2) => c1.SequenceEqual(c2),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToList()
            );

            modelBuilder.Entity<PublishSchedule>()
                .Property(p => p.CustomDays)
                .HasConversion(
                    v => string.Join(",", v.Select(d => d.ToString())),
                    v => v.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                          .Select(s => Enum.Parse<DayOfWeek>(s))
                          .ToList()
                )
                .Metadata
                .SetValueComparer(dayOfWeekComparer);

        }
    }
}
