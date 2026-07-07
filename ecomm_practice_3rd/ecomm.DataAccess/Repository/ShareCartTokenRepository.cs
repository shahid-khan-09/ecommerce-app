using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm_practice_3rd.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm.DataAccess.Repository
{
    public class ShareCartTokenRepository:Repository<ShareCartToken>,IShareCartTokenRepository
    {
        private readonly ApplicationDbContext _context;
        public ShareCartTokenRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
