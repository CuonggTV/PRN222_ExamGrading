using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using LionPetManagement_CuongTV.Repository.Models;
using LionPetManagement_CuongTV.Service;

namespace LionPetManagement_CuongTV.Pages.LionProfile
{
    public class IndexModel : PageModel
    {
        private readonly LionProfileService _profileService;

        public IndexModel(LionProfileService profileService)
        {
            _profileService = profileService;
        }

        public IList<LionPetManagement_CuongTV.Repository.Models.LionProfile> LionProfile { get;set; } = default!;

        public async Task OnGetAsync()
        {
            LionProfile = await _profileService.GetAllAsync();
        }
    }
}
