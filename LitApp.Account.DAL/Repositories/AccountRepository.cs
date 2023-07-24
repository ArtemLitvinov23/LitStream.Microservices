using Microsoft.EntityFrameworkCore;
using LitApp.Account.DAL.Repositories.Interfaces;
using LitApp.Account.DAL.Models.Entity;

namespace LitApp.Account.DAL.Repositories
{
    public class AccountRepository : IGenericRepository<AccountEntity>
    {
        private readonly DataContext _dataContext;

        public AccountRepository(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task CreateAsync(AccountEntity account)
        {
            await _dataContext.Accounts.AddAsync(account);
            await _dataContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var account = await _dataContext.Accounts.SingleOrDefaultAsync(x => x.Id == id);

            if (account is not null)
            {
                _dataContext.Remove(account);
                await _dataContext.SaveChangesAsync();
            }
        }

        public async Task<IList<AccountEntity>> GetAll()
        {
            var accounts = _dataContext.Accounts.AsQueryable();
            return await accounts.ToListAsync();
        }

        public async Task<AccountEntity?> GetByIdAsync(Guid id)
        {
            var accounts = _dataContext.Accounts.AsQueryable();
            return await accounts.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsync(AccountEntity update)
        {
            _dataContext.Accounts.Update(update);
            await _dataContext.SaveChangesAsync();
        }
    }
}
