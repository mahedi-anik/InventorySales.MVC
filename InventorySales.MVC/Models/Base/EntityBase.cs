namespace InventorySales.MVC.Models.Base
{
    public class EntityBase
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
    }
}
