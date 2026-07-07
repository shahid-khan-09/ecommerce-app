using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm_practice_3rd.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm.DataAccess.Repository
{
    public class ApplicationUserRepository:Repository<ApplicationUser>,IApplicationUserRepository
    {
        private readonly ApplicationDbContext _context;
        public ApplicationUserRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
