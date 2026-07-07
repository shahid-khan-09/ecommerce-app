using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm_practice_3rd.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;    //_context is  private readonly field
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Category = new CategoryRepository(context);   // category = property | initialize new object of property and also get the access repository of property
            CoverType = new CoverTypeRepository(context);
            Product = new ProductRepository(context);
            Company = new CompanyRepository(context);
            ApplicationUser = new ApplicationUserRepository(context);
            ShoppingCart = new ShoppingCartRepository(context);
            OrderHeader = new OrderHeaderRepository(context);
            OrderDetail = new OrderDetailRepository(context);
            ShareCartToken = new ShareCartTokenRepository(context);
        }
        public ICategoryRepository Category {private set; get; }  //private set;= allow property to be assigned inside iunitofwork

        public ICoverTypeRepository CoverType {private set; get; }
        public IProductReppsitory Product {private set; get; }
        public ICompanyRepository Company {private set; get; }
        public IApplicationUserRepository ApplicationUser{private set; get; }
        public IShoppingCartRepository ShoppingCart { private set; get; }
        public IOrderHeaderRepository OrderHeader { private set; get; }
        public IOrderDetailRepository OrderDetail { private set; get; }
        public IShareCartTokenRepository ShareCartToken { private set; get; }



        public void save()
        {
            _context.SaveChanges();
        }
    }
}
