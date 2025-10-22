using System.ComponentModel.DataAnnotations;

namespace MySalesMvc.Web.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [EmailAddress, StringLength(160)]
        public string? Email { get; set; }

        [Phone, StringLength(30)]
        public string? Phone { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
