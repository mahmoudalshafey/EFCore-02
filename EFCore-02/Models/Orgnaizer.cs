using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace EFCore_02.Models;

[Table("EventOrganizers")]
public class Organizer
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(150)]                       // optional: no [Required], nullable string
    public string? CompanyName { get; set; }

    public bool IsVerified { get; set; }

    // Navigations (relationships are configured on the Fluent side)
    public OrganizerProfile? Profile { get; set; }
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
