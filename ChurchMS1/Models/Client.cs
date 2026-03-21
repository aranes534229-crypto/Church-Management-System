using System;
using System.Collections.Generic;
using System.Text;

namespace ChurchMS1.Models
{
    public class Client
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;

        public string ContactNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;

        public string Status { get; set; } = "Active";
    }
}