using ecomm.Models;
using ecomm_practice_3rd.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm.DataAccess.Repository.IRepository
{
    public class OrderHeaderRepository:Repository<OrderHeader>,IOrderHeaderRepository
    {
        private readonly ApplicationDbContext _context;
        public OrderHeaderRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
