namespace PetGuardian.Web.ViewModels.Admin
{
    public class AllUsersViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public List<string> Roles { get; set; } = new();
        public int PetsCount { get; set; }
        public int CareRemindersCount { get; set; }
        public int HealthRecordsCount { get; set; }

    }
}
