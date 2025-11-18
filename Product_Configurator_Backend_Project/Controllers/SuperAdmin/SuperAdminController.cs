using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Product_Configurator_Backend.Data;
using Product_Configurator_Backend.Models;

namespace Product_Configurator_Backend.Controllers.SuperAdmin
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "SuperAdmin")] // Only SuperAdmin
    public class SuperAdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SuperAdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("add-domain")]
        public async Task<IActionResult> AddInternalDomain([FromBody] InternalDomain model)
        {
            if (string.IsNullOrWhiteSpace(model.DomainName) ||
                string.IsNullOrWhiteSpace(model.Department) ||
                string.IsNullOrWhiteSpace(model.UserEmail) ||
                string.IsNullOrWhiteSpace(model.UserRole))
            {
                return BadRequest(new { message = "All fields are required" });
            }

            if (await _context.InternalDomains.AnyAsync(d => d.DomainName == model.DomainName))
                return BadRequest(new { message = "Domain already exists" });

            var domain = new InternalDomain
            {
                DomainName = model.DomainName,
                Department = model.Department,
                UserEmail = model.UserEmail,
                UserRole = model.UserRole,
                IsActive = true
            };

            _context.InternalDomains.Add(domain);
            await _context.SaveChangesAsync();

            return Ok(domain); 
        }

        [HttpGet("list-domains")]
        public async Task<IActionResult> ListDomains()
        {
            var domains = await _context.InternalDomains.ToListAsync();
            return Ok(domains); 
        }

        [HttpDelete("delete-domain/{id}")]
        public async Task<IActionResult> DeleteDomain(int id)
        {
            var domain = await _context.InternalDomains.FindAsync(id);
            if (domain == null)
                return NotFound(new { message = "Domain not found" });

            _context.InternalDomains.Remove(domain);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Domain deleted successfully" });
        }


        [HttpPost("toggle-domain-status/{id}")]
        public async Task<IActionResult> ToggleDomainStatus(int id)
        {
            var domain = await _context.InternalDomains.FindAsync(id);
            if (domain == null) return NotFound("Domain not found");

            domain.IsActive = !domain.IsActive;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Domain {domain.DomainName} is now {(domain.IsActive ? "Active" : "Inactive")}" });
        }

    }
}
