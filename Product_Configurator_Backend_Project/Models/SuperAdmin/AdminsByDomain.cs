using System.ComponentModel.DataAnnotations;

namespace Product_Configurator_Backend.Models.SuperAdmin
{
    public class AdminsByDomain
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; }
        public string AdminEmail { get; set; }
        public string DomainName { get; set; }
    }
}
