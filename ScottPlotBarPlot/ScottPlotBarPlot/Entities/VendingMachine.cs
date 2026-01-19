using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScottPlotBarPlot.Entities
{
    public class VendingMachine
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string InventoryNumber { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public int Money { get; set; }
        public string Status { get; set; }
        public string Model { get; set; }
        public int TotalMoney { get; set; }
        public string SerialNumber { get; set; }
        public string Manufacturer { get; set; }
        public DateTime DateOfManufacture { get; set; }
        public DateTime DateOfСommissioning { get; set; }
        public DateTime DateOfLastCheck { get; set; }
        public int CheckInterval { get; set; }
        public int Resource { get; set; }
        public DateTime NextCheck { get; set; }
        public int CheckTime { get; set; }
        public string CountryOfOrigin { get; set; }
        public DateTime InventorizationDate { get; set; }
        public int TechnicianID { get; set; }

    }
    public class Product
    {
        public int ID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public int InStock { get; set; }
        public int MinimumStock { get; set; }
        public int AverageSalesPerDay { get; set; }
    }
    public class Sales
    {
        public int Id { get; set; }
        public int MachineId { get; set; }
        public int ProductId { get; set; }
        public int Amount { get; set; }
        public decimal SummOfSale { get; set; }
        public DateTime SaleDate { get; set; }
        public string MethodOfSale { get; set; }
    }
    public class Users
    {
        public int Id { get; set; }
        public string FIO { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }
    public class Service
    {
        public int RecordId { get; set; }
        public int MachineID { get; set; }
        public DateTime DateOfService { get; set; }
        public string Description { get; set; }
        public string Problems { get; set; }
        public int Employee { get; set; }
    }
}
