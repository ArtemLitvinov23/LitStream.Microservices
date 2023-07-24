using LitApp.Account.DAL.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace LitApp.Account.DAL
{
    public class DataContext : DbContext
    {
        public DbSet<AccountEntity> Accounts { get; set; } = null!;

        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    }
}
