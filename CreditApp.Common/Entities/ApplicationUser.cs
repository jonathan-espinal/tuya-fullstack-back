using Microsoft.AspNetCore.Identity;


namespace CreditApp.Common.Entities;


public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public ICollection<Card> Cards { get; set; } = new List<Card>();
}
