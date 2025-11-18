using System;

namespace Product_Configurator_Backend.Models
{
    public class UserLoginAudit
    {
        public int Id { get; set; }

        public string? UserId { get; set; }   // Link to AspNetUsers
        public string? UserName { get; set; }
        public string? Email { get; set; }

        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; } // Browser / device info

        public DateTime LoginTimeUtc { get; set; }
        public bool IsSuccessful { get; set; }
        public string? FailureReason { get; set; }
    }
}
