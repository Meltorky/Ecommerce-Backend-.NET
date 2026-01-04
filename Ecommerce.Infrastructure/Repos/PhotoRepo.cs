using Ecommerce.Application.Interfaces.IRepos;
using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Repos
{
    public class PhotoRepo : GenericRepo<Photo> , IPhotoRepo
    {
        private readonly AppDbContext _context;

        public PhotoRepo(AppDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
