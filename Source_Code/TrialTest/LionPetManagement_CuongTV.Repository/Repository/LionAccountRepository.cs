using LionPetManagement_CuongTV.Repository.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LionPetManagement_CuongTV.Repository.Repository
{
    public class LionAccountRepository
    {
        public SU25LionDBContext _dbContext;
        public LionAccountRepository()
            => _dbContext ??= new SU25LionDBContext();

        public async Task<LionAccount> GetAccountByEmailAndPasswordAsync(string email, string password)
        {
            var entity = await _dbContext.LionAccounts.FirstOrDefaultAsync(a => a.Email.Equals(email) && a.Password.Equals(password));
            return entity;
        }

    }
}
