using System.ComponentModel.DataAnnotations;

namespace Product_Configurator_Backend.Models
{
    public class InternalDomain
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string DomainName { get; set; }

        [Required]
        [MaxLength(100)]
        public string Department { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        [MaxLength(255)]
        public string UserEmail { get; set; }  

        [Required]
        [MaxLength(100)]
        public string UserRole { get; set; }   


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
