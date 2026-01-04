using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Interfaces.IRepos
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepo ProductRepo { get; }
        ICategoryRepo CategoryRepo { get; }
        IPhotoRepo PhotoRepo { get; }

        Task<int> SaveChangesAsync();
    }
}
