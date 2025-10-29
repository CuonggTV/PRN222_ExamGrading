using LionPetManagement_CuongTV.Repository.Models;
using LionPetManagement_CuongTV.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LionPetManagement_CuongTV.Service
{
    public class LionAccountService
    {
        private readonly LionAccountRepository _repo;
        public LionAccountService() => _repo = new LionAccountRepository();
        public LionAccountService(LionAccountRepository repo) { _repo = repo; }

        public async Task<LionAccount> GetUserAccount(string email, string password)
        {
            return await _repo.GetAccountByEmailAndPasswordAsync(email, password);
        }
    }
}
