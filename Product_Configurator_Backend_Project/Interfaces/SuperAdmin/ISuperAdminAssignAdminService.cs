using Product_Configurator_Backend.Models.SuperAdmin;

namespace Product_Configurator_Backend.Interfaces.SuperAdmin
{
    public interface ISuperAdminAssignAdminService
    {
        Task<IEnumerable<AssignedAdminResponse>> GetAssignedAdminsAsync();
        Task<AssignAdminResult> AssignAdminAsync(AssignAdminRequest request);
        Task<AssignAdminResult> RemoveAdminAsync(string adminId);
    }
}
