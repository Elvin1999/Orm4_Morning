using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test4.Domain.Abstraction;
using Test4.Domain.Entities;

namespace Test4.DataAccess
{
    public class OrderRepository : IOrderRepository
    {
        private readonly FluentContext _context;
        public OrderRepository(FluentContext context)
        {
            _context = context;
        }

        public void AddData(Order data)
        {
            throw new NotImplementedException();
        }

        public void DeleteData(Order data)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Order> GetAll()
        {
            throw new NotImplementedException();
        }

        public Order GetData(int id)
        {
            throw new NotImplementedException();
        }

        public bool SaveChanges()
        {
            throw new NotImplementedException();
        }

        public void UpdateData(Order data)
        {
            throw new NotImplementedException();
        }
    }
}
