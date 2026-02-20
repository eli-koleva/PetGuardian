using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Services.Models.AdminUsers
{
    public class UserListItemDto
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public int PetsCount { get; set; }
        public int CareRemindersCount { get; set; }
        public int HealthRecordsCount { get; set; }


        public List<string> Roles { get; set; } = new();
    }
}
