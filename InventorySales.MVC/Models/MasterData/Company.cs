using InventorySales.MVC.Models.Base;

namespace InventorySales.MVC.Models.MasterData
{
    public class Company : AuditTrailBase
    {
        public string? CompanyName { get; set; }
        public string? MobileOne { get; set; }
        public string? MobileTwo { get; set; }
        public string? Telephone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? LogoURL { get; set; }
    }
}
