using LionPetManagement_CuongTV.Repository.Models;
using LionPetManagement_CuongTV.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LionPetManagement_CuongTV.Service
{
    public class LionProfileService
    {
        private readonly LionProfileRepository _repo;
        public LionProfileService() => _repo = new LionProfileRepository();
        public LionProfileService(LionProfileRepository repo) { _repo = repo; }

        public async Task<List<LionProfile>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }
    }
}
