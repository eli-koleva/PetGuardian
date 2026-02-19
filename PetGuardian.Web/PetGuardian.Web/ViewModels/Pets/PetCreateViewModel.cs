using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Web.ViewModels.Pets
{
    public class PetCreateViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string Breed { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public double Weight { get; set; }
        public int OwnerId { get; set; }
    }
}
