using BUS.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Linq.Expressions;
//using DAO.UnitOfWork;
using DAO.Repository;
using DAO.Interface;

namespace BUS.Services
{
    public class CustomerServices : Services<Customer>, ICustomerServices
    {
        private static CustomerServices instance;
        private CustomerRepository customerRepository;

        private CustomerServices() : base()
        {
            customerRepository = new CustomerRepository();
        }

        public static CustomerServices getInstance()
        {
            if(instance == null)
            {
                instance = new CustomerServices();
            }
            return instance;
        }


       
        public IEnumerable<Customer> getCustomers()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Customer> searchByName(string request)
        {
            //throw new NotImplementedException();
            return customerRepository.searchByName(request);
        }
        public bool isCustomerIdExist(string id)
        {
            Expression<Func<Customer, bool>> predicate = m => m.CustomerId.Equals(id);
            var customer = customerRepository.Find(predicate);
            return customer.FirstOrDefault() == null ? false : true;
        }
        public bool isICNumberExist(string icNumber)
        {
            Expression<Func<Customer, bool>> predicate = m => m.ICNumber.Equals(icNumber);
            var customer = customerRepository.Find(predicate);
            return customer.FirstOrDefault() == null ? false : true;
        }
    }
}
