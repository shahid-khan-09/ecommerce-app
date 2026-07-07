using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        ICategoryRepository Category {  get; }    //category= property | when this property call by _unitofwork from controller, it pass the object of iCategoryRepository 
        ICoverTypeRepository CoverType { get; }
        IProductReppsitory Product { get; }
        ICompanyRepository Company { get; }
        IApplicationUserRepository ApplicationUser { get; }
        IShoppingCartRepository ShoppingCart { get; }
        IOrderHeaderRepository OrderHeader { get; }
        IOrderDetailRepository OrderDetail { get; }
        IShareCartTokenRepository ShareCartToken { get; }
        void save();  //Save at once even having Number of Repositories
    }
}
