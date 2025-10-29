using LionPetManagement_CuongTV.Repository.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LionPetManagement_CuongTV.Repository.Repository
{
    public class LionProfileRepository
    {
        public SU25LionDBContext _dbContext;
        public LionProfileRepository()
            => _dbContext ??= new SU25LionDBContext();

        public async Task<List<LionProfile>> GetAllAsync()
        {
            return await _dbContext.LionProfiles.Include(lp => lp.LionType)
                .ToListAsync();
        }

    }
}
