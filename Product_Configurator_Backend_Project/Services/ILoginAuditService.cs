using Product_Configurator_Backend.Models;
using System.Threading.Tasks;

namespace Product_Configurator_Backend.Services
{
    public interface ILoginAuditService
    {
        Task LogLoginAsync(ApplicationUser user, bool success, string reason = null);
    }
}
