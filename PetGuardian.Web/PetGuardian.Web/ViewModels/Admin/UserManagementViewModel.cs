namespace PetGuardian.Web.ViewModels.Admin
{
    public class UserManagementViewModel
    {
        public IReadOnlyCollection<AllUsersViewModel> Users { get; set; } = Array.Empty<AllUsersViewModel>();
    }
}
