using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm_practice_3rd.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm.DataAccess.Repository
{
    public class OrderDetailRepository : Repository<OrderDetail>, IOrderDetailRepository
    {
        private readonly ApplicationDbContext _context;
        public OrderDetailRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
