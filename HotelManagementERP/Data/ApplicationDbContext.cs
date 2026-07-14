using HotelManagementERP.Models.Audit;
using HotelManagementERP.Models.Billing;
using HotelManagementERP.Models.CheckIn;
using HotelManagementERP.Models.Checkout;
using HotelManagementERP.Models.Guest;
using HotelManagementERP.Models.HotelSettings;
using HotelManagementERP.Models.Housekeeping;
using HotelManagementERP.Models.Identity;
using HotelManagementERP.Models.Reservation;
using HotelManagementERP.Models.Room;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Security.Claims;
using System.Text.Json;

namespace HotelManagementERP.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly IHttpContextAccessor? _httpContextAccessor;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            IHttpContextAccessor? httpContextAccessor = null)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<RoomAmenity> RoomAmenities { get; set; }
        public DbSet<RoomAmenityAssignment> RoomAmenityAssignments { get; set; }
        public DbSet<RoomImage> RoomImages { get; set; }
        public DbSet<RoomMaintenance> RoomMaintenances { get; set; }
        public DbSet<RoomStatusHistory> RoomStatusHistories { get; set; }
        public DbSet<RoomPricingHistory> RoomPricingHistories { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<CheckIn> CheckIns { get; set; }
        public DbSet<HotelSettings> HotelSettings { get; set; }
        public DbSet<Checkout> Checkouts { get; set; }
        public DbSet<Billing> Billings { get; set; }
        public DbSet<HousekeepingTask> HousekeepingTasks { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Room>()
                .Property(x => x.Price)
                .HasPrecision(18, 2);

            builder.Entity<RoomType>()
                .Property(x => x.BaseRate)
                .HasPrecision(18, 2);

            builder.Entity<RoomType>()
                .Property(x => x.RoomSize)
                .HasPrecision(18, 2);

            builder.Entity<RoomMaintenance>()
                .Property(x => x.Cost)
                .HasPrecision(18, 2);

            builder.Entity<RoomPricingHistory>()
                .Property(x => x.OldPrice)
                .HasPrecision(18, 2);

            builder.Entity<RoomPricingHistory>()
                .Property(x => x.NewPrice)
                .HasPrecision(18, 2);

            builder.Entity<Reservation>()
                .Property(x => x.TotalAmount)
                .HasPrecision(18, 2);

            builder.Entity<Reservation>()
                .Property(x => x.DownPayment)
                .HasPrecision(18, 2);

            builder.Entity<HotelSettings>()
                .Property(x => x.LateCheckoutFeePerHour)
                .HasPrecision(18, 2);

            builder.Entity<HotelSettings>()
                .Property(x => x.TaxRate)
                .HasPrecision(18, 2);

            builder.Entity<HotelSettings>()
                .Property(x => x.ServiceCharge)
                .HasPrecision(18, 2);

            builder.Entity<Checkout>()
                .HasOne(x => x.CheckIn)
                .WithMany()
                .HasForeignKey(x => x.CheckInId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Checkout>()
                .HasOne(x => x.Guest)
                .WithMany()
                .HasForeignKey(x => x.GuestId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Checkout>()
                .HasOne(x => x.Room)
                .WithMany()
                .HasForeignKey(x => x.RoomId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Checkout>()
                .HasOne(x => x.Reservation)
                .WithMany()
                .HasForeignKey(x => x.ReservationId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<HousekeepingTask>()
                .HasOne(x => x.Checkout)
                .WithMany()
                .HasForeignKey(x => x.CheckoutId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<HousekeepingTask>()
                .HasOne(x => x.Room)
                .WithMany()
                .HasForeignKey(x => x.RoomId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<HousekeepingTask>()
                .HasOne(x => x.Guest)
                .WithMany()
                .HasForeignKey(x => x.GuestId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<HousekeepingTask>()
                .HasOne(x => x.CheckIn)
                .WithMany()
                .HasForeignKey(x => x.CheckInId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Billing>()
                .HasOne(x => x.Checkout)
                .WithMany()
                .HasForeignKey(x => x.CheckoutId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Reservation>()
                .HasOne(x => x.Room)
                .WithMany(x => x.ReservedReservations)
                .HasForeignKey(x => x.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Reservation>()
                .HasOne(x => x.AssignedRoom)
                .WithMany(x => x.AssignedReservations)
                .HasForeignKey(x => x.AssignedRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Billing>().Property(x => x.SubTotal).HasPrecision(18, 2);
            builder.Entity<Billing>().Property(x => x.TaxRate).HasPrecision(18, 2);
            builder.Entity<Billing>().Property(x => x.TaxAmount).HasPrecision(18, 2);
            builder.Entity<Billing>().Property(x => x.ServiceChargeRate).HasPrecision(18, 2);
            builder.Entity<Billing>().Property(x => x.ServiceChargeAmount).HasPrecision(18, 2);
            builder.Entity<Billing>().Property(x => x.TotalAmount).HasPrecision(18, 2);
            builder.Entity<Billing>().Property(x => x.AmountReceived).HasPrecision(18, 2);
            builder.Entity<Billing>().Property(x => x.ChangeAmount).HasPrecision(18, 2);

            builder.Entity<AuditLog>()
                .Property(x => x.UserId)
                .HasMaxLength(450);

            builder.Entity<AuditLog>()
                .Property(x => x.UserName)
                .HasMaxLength(256);

            builder.Entity<AuditLog>()
                .Property(x => x.UserRole)
                .HasMaxLength(120);

            builder.Entity<AuditLog>()
                .Property(x => x.Action)
                .HasMaxLength(50);

            builder.Entity<AuditLog>()
                .Property(x => x.Module)
                .HasMaxLength(120);

            builder.Entity<AuditLog>()
                .Property(x => x.EntityName)
                .HasMaxLength(120);

            builder.Entity<AuditLog>()
                .Property(x => x.EntityId)
                .HasMaxLength(100);

            builder.Entity<AuditLog>()
                .Property(x => x.IpAddress)
                .HasMaxLength(80);

            builder.Entity<AuditLog>()
                .HasIndex(x => x.CreatedAt);

            builder.Entity<AuditLog>()
                .HasIndex(x => x.Module);

            builder.Entity<AuditLog>()
                .HasIndex(x => x.Action);
        }

        public override int SaveChanges()
        {
            var auditEntries = CreateAuditEntries();
            var result = base.SaveChanges();

            SaveAuditEntries(auditEntries);

            return result;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var auditEntries = CreateAuditEntries();
            var result = await base.SaveChangesAsync(cancellationToken);

            await SaveAuditEntriesAsync(auditEntries, cancellationToken);

            return result;
        }

        private List<PendingAuditEntry> CreateAuditEntries()
        {
            ChangeTracker.DetectChanges();

            var entries = new List<PendingAuditEntry>();
            var user = _httpContextAccessor?.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var userName = user?.Identity?.Name ?? "System";
            var userRole = user?.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Role)?.Value ?? "System";
            var ipAddress = _httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "";

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog ||
                    entry.State == EntityState.Detached ||
                    entry.State == EntityState.Unchanged)
                    continue;

                var entityName = entry.Metadata.ClrType.Name;
                var action = GetAction(entry.State);
                var module = GetModule(entityName);
                var oldValues = new Dictionary<string, object?>();
                var newValues = new Dictionary<string, object?>();
                var changedColumns = new List<string>();

                foreach (var property in entry.Properties)
                {
                    if (property.Metadata.IsPrimaryKey())
                        continue;

                    var propertyName = property.Metadata.Name;

                    if (ShouldIgnoreProperty(propertyName))
                        continue;

                    if (entry.State == EntityState.Added)
                    {
                        newValues[propertyName] = property.CurrentValue;
                        changedColumns.Add(propertyName);
                    }
                    else if (entry.State == EntityState.Deleted)
                    {
                        oldValues[propertyName] = property.OriginalValue;
                        changedColumns.Add(propertyName);
                    }
                    else if (entry.State == EntityState.Modified && property.IsModified)
                    {
                        var oldValue = property.OriginalValue;
                        var newValue = property.CurrentValue;

                        if (Equals(oldValue, newValue))
                            continue;

                        oldValues[propertyName] = oldValue;
                        newValues[propertyName] = newValue;
                        changedColumns.Add(propertyName);
                    }
                }

                if (!changedColumns.Any())
                    continue;

                var auditLog = new AuditLog
                {
                    UserId = userId,
                    UserName = userName,
                    UserRole = userRole,
                    Action = action,
                    Module = module,
                    EntityName = entityName,
                    EntityId = GetPrimaryKey(entry),
                    ChangedColumns = string.Join(", ", changedColumns),
                    OldValues = SerializeAuditValue(oldValues),
                    NewValues = SerializeAuditValue(newValues),
                    IpAddress = ipAddress,
                    CreatedAt = DateTime.Now
                };

                auditLog.Description = BuildDescription(
                    action,
                    module,
                    entityName,
                    auditLog.EntityId,
                    changedColumns);

                entries.Add(new PendingAuditEntry(entry, auditLog));
            }

            return entries;
        }

        private void SaveAuditEntries(List<PendingAuditEntry> entries)
        {
            if (!entries.Any())
                return;

            foreach (var item in entries)
            {
                item.Log.EntityId = GetPrimaryKey(item.Entry);
                AuditLogs.Add(item.Log);
            }

            base.SaveChanges();
        }

        private async Task SaveAuditEntriesAsync(
            List<PendingAuditEntry> entries,
            CancellationToken cancellationToken)
        {
            if (!entries.Any())
                return;

            foreach (var item in entries)
            {
                item.Log.EntityId = GetPrimaryKey(item.Entry);
                AuditLogs.Add(item.Log);
            }

            await base.SaveChangesAsync(cancellationToken);
        }

        private static string GetAction(EntityState state)
        {
            return state switch
            {
                EntityState.Added => "Created",
                EntityState.Modified => "Updated",
                EntityState.Deleted => "Deleted",
                _ => "Changed"
            };
        }

        private static string GetModule(string entityName)
        {
            return entityName switch
            {
                "Reservation" => "Reservations",
                "Guest" => "Guests",
                "Room" => "Rooms",
                "RoomType" => "Room Configuration",
                "RoomStatusHistory" => "Rooms",
                "RoomPricingHistory" => "Rooms",
                "RoomMaintenance" => "Rooms",
                "CheckIn" => "Check In",
                "Checkout" => "Check Out",
                "Billing" => "Billing",
                "HousekeepingTask" => "Housekeeping",
                "HotelSettings" => "Hotel Settings",
                "ApplicationUser" => "User Management",
                _ => entityName
            };
        }

        private static bool ShouldIgnoreProperty(string propertyName)
        {
            var ignored = new[]
            {
                "CreatedDate",
                "UpdatedDate",
                "CreatedAt",
                "UpdatedAt",
                "CreatedBy",
                "UpdatedBy",
                "ConcurrencyStamp",
                "SecurityStamp",
                "PasswordHash",
                "NormalizedUserName",
                "NormalizedEmail",
                "LockoutEnd"
            };

            return ignored.Contains(propertyName);
        }

        private static string GetPrimaryKey(EntityEntry entry)
        {
            var key = entry.Metadata.FindPrimaryKey();

            if (key == null)
                return "";

            var values = new List<string>();

            foreach (var property in key.Properties)
            {
                var entryProperty = entry.Property(property.Name);

                if (entryProperty.IsTemporary)
                    continue;

                var value = entryProperty.CurrentValue;

                if (value == null)
                    continue;

                if (value is int intValue && intValue <= 0)
                    continue;

                if (value is long longValue && longValue <= 0)
                    continue;

                var text = value.ToString();

                if (!string.IsNullOrWhiteSpace(text))
                    values.Add(text);
            }

            return string.Join(", ", values);
        }

        private static string SerializeAuditValue(Dictionary<string, object?> values)
        {
            if (!values.Any())
                return "";

            return JsonSerializer.Serialize(values, new JsonSerializerOptions
            {
                WriteIndented = false
            });
        }

        private static string BuildDescription(
            string action,
            string module,
            string entityName,
            string entityId,
            List<string> changedColumns)
        {
            if (action == "Created")
                return $"Created a new {module} record.";

            if (action == "Deleted")
                return $"Deleted a {module} record.";

            return $"Updated {module} fields: {string.Join(", ", changedColumns)}.";
        }

        private sealed class PendingAuditEntry
        {
            public PendingAuditEntry(EntityEntry entry, AuditLog log)
            {
                Entry = entry;
                Log = log;
            }

            public EntityEntry Entry { get; }
            public AuditLog Log { get; }
        }
    }
}