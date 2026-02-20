using Microsoft.AspNetCore.Identity;

namespace PetGuardian.Data.Entities
{
    public class PUser : IdentityUser
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Role { get; set; } = string.Empty;
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}
