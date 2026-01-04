using Ecommerce.Application.Interfaces.IRepos;
using Ecommerce.Infrastructure.Data;

namespace Ecommerce.Infrastructure.Repos
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public IProductRepo ProductRepo { get; }
        public ICategoryRepo CategoryRepo { get; }
        public IPhotoRepo PhotoRepo { get; }
        

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            ProductRepo = new ProductRepo(context);
            CategoryRepo = new CategoryRepo(context);
            PhotoRepo = new PhotoRepo(context);
        }


        public void Dispose()
        {
            _context.Dispose();
        }


        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
