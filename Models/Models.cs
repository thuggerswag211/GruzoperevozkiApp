using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GruzBormash.Models
{

    public enum UserRole
    {
        Диспетчер = 1,
        Логист = 2,
        Администратор = 3
    }

    public enum RequestStatus
    {
        Новая = 1,
        Назначена = 2,
        Выполнена = 3,
        Отменена = 4
    }

    public enum TripStatus
    {
        Запланирован = 1,
        ВПути = 2,
        Завершён = 3,
        Отменён = 4
    }

    public class User
    {
        [Key] public int UserId { get; set; }
        [Required, MaxLength(150)] public string FullName { get; set; }
        [Required, MaxLength(50)] public string Login { get; set; }
        [Required, MaxLength(256)] public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class Vehicle
    {
        [Key] public int VehicleId { get; set; }
        [Required, MaxLength(20)] public string RegNumber { get; set; } 
        [Required, MaxLength(100)] public string Brand { get; set; } 
        [MaxLength(50)] public string VehicleType { get; set; } 

        public decimal LoadCapacity { get; set; } 
        public decimal FuelNorm { get; set; }  

        public bool IsActive { get; set; } = true;
        [MaxLength(300)] public string Notes { get; set; }

        public virtual ICollection<Trip> Trips { get; set; }
    }

    public class Driver
    {
        [Key] public int DriverId { get; set; }
        [Required, MaxLength(150)] public string FullName { get; set; }
        [MaxLength(30)] public string LicenseNum { get; set; }  // Номер ВУ
        [MaxLength(20)] public string Phone { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? HiredDate { get; set; }

        public virtual ICollection<Trip> Trips { get; set; }
    }


    public class Counterparty
    {
        [Key] public int CounterpartyId { get; set; }
        [Required, MaxLength(200)] public string Name { get; set; }
        [MaxLength(300)] public string Address { get; set; }
        [MaxLength(50)] public string INN { get; set; }
        [MaxLength(20)] public string Phone { get; set; }
        [MaxLength(150)] public string Contact { get; set; } 
        public bool IsActive { get; set; } = true;

        public virtual ICollection<TransportRequest> Requests { get; set; }
    }


    public class CargoType
    {
        [Key] public int CargoTypeId { get; set; }
        [Required, MaxLength(150)] public string Name { get; set; }
        [MaxLength(20)] public string Unit { get; set; } = "т";
        [MaxLength(300)] public string Notes { get; set; }

        public virtual ICollection<TransportRequest> Requests { get; set; }
    }

    public class TransportRequest
    {
        [Key] public int RequestId { get; set; }
        [Required, MaxLength(30)] public string RequestNumber { get; set; }

        [ForeignKey("Counterparty")] public int CounterpartyId { get; set; }
        public virtual Counterparty Counterparty { get; set; }

        [ForeignKey("CargoType")] public int CargoTypeId { get; set; }
        public virtual CargoType CargoType { get; set; }

        [MaxLength(300)] public string LoadAddress { get; set; } 
        [MaxLength(300)] public string UnloadAddress { get; set; } 

        public decimal CargoWeight { get; set; } 

        public decimal? Distance { get; set; } 

        public DateTime RequestDate { get; set; } = DateTime.Now;
        public DateTime? RequiredDate { get; set; }  

        public RequestStatus Status { get; set; } = RequestStatus.Новая;
        [MaxLength(500)] public string Notes { get; set; }

        [ForeignKey("CreatedByUser")] public int CreatedByUserId { get; set; }
        public virtual User CreatedByUser { get; set; }

        public virtual ICollection<Trip> Trips { get; set; }
    }


    public class Trip
    {
        [Key] public int TripId { get; set; }
        [Required, MaxLength(30)] public string TripNumber { get; set; }

        [ForeignKey("Request")] public int RequestId { get; set; }
        public virtual TransportRequest Request { get; set; }

        [ForeignKey("Vehicle")] public int VehicleId { get; set; }
        public virtual Vehicle Vehicle { get; set; }

        [ForeignKey("Driver")] public int DriverId { get; set; }
        public virtual Driver Driver { get; set; }

        public DateTime DepartureDate { get; set; }
        public DateTime? ArrivalDate { get; set; }

        public decimal? DistanceFact { get; set; }
        public decimal? FuelFact { get; set; }
        public decimal? TripCost { get; set; }

        public TripStatus Status { get; set; } = TripStatus.Запланирован;
        [MaxLength(500)] public string Notes { get; set; }

        [ForeignKey("CreatedByUser")] public int CreatedByUserId { get; set; }
        public virtual User CreatedByUser { get; set; }

        public virtual ICollection<Waybill> Waybills { get; set; }
    }

    public class Waybill
    {
        [Key] public int WaybillId { get; set; }

        [Required, MaxLength(30)] public string WaybillNumber { get; set; }

        [Required]
        [ForeignKey("Trip")]
        public int TripId { get; set; }

        public virtual Trip Trip { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.Now;
        public DateTime? ReturnDate { get; set; }


        public decimal OdometerStart { get; set; }
        public decimal? OdometerEnd { get; set; }
        public decimal FuelIssued { get; set; }
        public decimal? FuelReturn { get; set; }

        [MaxLength(150)] public string IssuedBy { get; set; }
        [MaxLength(500)] public string Notes { get; set; }

        [ForeignKey("CreatedByUser")] public int CreatedByUserId { get; set; }
        public virtual User CreatedByUser { get; set; }
    }
}