using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_02.Models
{
    public class OrganizerProfile
    {
        public int OrganizerId { get; set; }          
        public string? Biography { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? LogoUrl { get; set; }

        public Organizer Organizer { get; set; } = null!;
    }
}
