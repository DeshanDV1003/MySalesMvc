using System.ComponentModel.DataAnnotations;

namespace MySalesMvc.Web.Models
{
    public class Item
    {
        public int Id { get; set; }

        [Required, StringLength(30)]
        public string Code { get; set; } = string.Empty;

        [Required, StringLength(160)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 9999999)]
        public decimal CostPrice { get; set; }

        [Range(0, 9999999)]
        public decimal SellPrice { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
