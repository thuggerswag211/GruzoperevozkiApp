using GruzBormash.Models;
using System.Data.Entity;
using System.Reflection.Emit;
using System.Linq;

namespace GruzBormash.AppData
{
    /// <summary>
    /// EF6 DbContext для АИС Груз-Борхиммаш.
    /// База создаётся пустой — данные загружаются из SQL\GruzBormash_Data.sql
    /// </summary>
    public class GruzContext : DbContext
    {
        public GruzContext() : base("DefaultConnection") { }

        public DbSet<User>              Users         { get; set; }
        public DbSet<Vehicle>           Vehicles      { get; set; }
        public DbSet<Driver>            Drivers       { get; set; }
        public DbSet<Counterparty>      Counterparties{ get; set; }
        public DbSet<CargoType>         CargoTypes    { get; set; }
        public DbSet<TransportRequest>  Requests      { get; set; }
        public DbSet<Trip>              Trips         { get; set; }
        public DbSet<Waybill>           Waybills      { get; set; }

        protected override void OnModelCreating(DbModelBuilder mb)
        {
            // Заявка → пользователь (создал)
            mb.Entity<TransportRequest>()
              .HasRequired(r => r.CreatedByUser)
              .WithMany()
              .HasForeignKey(r => r.CreatedByUserId)
              .WillCascadeOnDelete(false);

            // Заявка → контрагент
            mb.Entity<TransportRequest>()
              .HasRequired(r => r.Counterparty)
              .WithMany(c => c.Requests)
              .HasForeignKey(r => r.CounterpartyId)
              .WillCascadeOnDelete(false);

            // Заявка → тип груза
            mb.Entity<TransportRequest>()
              .HasRequired(r => r.CargoType)
              .WithMany(c => c.Requests)
              .HasForeignKey(r => r.CargoTypeId)
              .WillCascadeOnDelete(false);

            // Рейс → заявка
            mb.Entity<Trip>()
              .HasRequired(t => t.Request)
              .WithMany(r => r.Trips)
              .HasForeignKey(t => t.RequestId)
              .WillCascadeOnDelete(false);

            // Рейс → ТС
            mb.Entity<Trip>()
              .HasRequired(t => t.Vehicle)
              .WithMany(v => v.Trips)
              .HasForeignKey(t => t.VehicleId)
              .WillCascadeOnDelete(false);

            // Рейс → водитель
            mb.Entity<Trip>()
              .HasRequired(t => t.Driver)
              .WithMany(d => d.Trips)
              .HasForeignKey(t => t.DriverId)
              .WillCascadeOnDelete(false);

            // Рейс → пользователь
            mb.Entity<Trip>()
              .HasRequired(t => t.CreatedByUser)
              .WithMany()
              .HasForeignKey(t => t.CreatedByUserId)
              .WillCascadeOnDelete(false);

            // Путевой лист → рейс (1:1)
            mb.Entity<Waybill>()
    .HasRequired(w => w.Trip)
    .WithMany(t => t.Waybills)  // Здесь должно быть свойство-коллекция
    .HasForeignKey(w => w.TripId)
    .WillCascadeOnDelete(true);

            // Путевой лист → пользователь
            mb.Entity<Waybill>()
              .HasRequired(w => w.CreatedByUser)
              .WithMany()
              .HasForeignKey(w => w.CreatedByUserId)
              .WillCascadeOnDelete(false);
        }

    }
}
