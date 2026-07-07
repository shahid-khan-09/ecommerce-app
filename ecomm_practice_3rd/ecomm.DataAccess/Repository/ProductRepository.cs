using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm_practice_3rd.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm.DataAccess.Repository
{
    public class ProductRepository:Repository<Product>,IProductReppsitory
    {
        private readonly ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext context):base(context)  // Call the constructor of baseClass (Repository)
        {
            _context=context;
        }
    }
}
