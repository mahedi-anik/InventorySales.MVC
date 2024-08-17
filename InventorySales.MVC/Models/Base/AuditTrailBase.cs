using System.ComponentModel.DataAnnotations;

namespace InventorySales.MVC.Models.Base
{
    public class AuditTrailBase : EntityBase
    {
        public AuditTrailBase()
        {
            CreatedDate = DateTime.Now;
            IsActive = true;
        }

        [Required]
        public string CreatedBy { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [Required]
        public bool IsActive { get; set; }
    }
}
