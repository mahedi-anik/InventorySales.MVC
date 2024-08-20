using System.ComponentModel.DataAnnotations;

namespace InventorySales.MVC.Models.Base
{
    public class AuditTrailBase 
    {
        public AuditTrailBase()
        {
            CreatedDate = DateTime.Now;
            IsActive = true;
        }
        [Key]
        public int Id { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
