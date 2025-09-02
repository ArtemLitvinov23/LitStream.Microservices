namespace LitApp.Account.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<T>
    {
        public Task<IList<T>> GetAll();

        public Task<T?> GetByIdAsync(Guid id);

        public Task CreateAsync(T entity);

        public Task UpdateAsync(T entity);

        public Task DeleteAsync(Guid id);
    }
}
