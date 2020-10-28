using DAO.Interface;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Repository
{
    public class CustomerRepository : Repository<Customer>
    {
        public CustomerRepository() : base() { }
        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }

        public IEnumerable<Customer> getAll()
        {
            var customers = from n in context.Customers
                            select n;
            return customers.ToList();
        }
        //public IEnumerable<Customer> getCustomerFromGITID(string gitID)
        //{
        //    var result = from c in context.Customers
        //                 join g in (from tmp in context.GITDetails
        //                            where tmp.GITId == gitID
        //                            select tmp)
        //                 on c.CustomerId equals g.CustomerId
        //                 select new Customer
        //                 {
        //                     CustomerId = c.CustomerId,

        //                 };
        //    return result.ToList();
        //}
        public IEnumerable<Customer> searchByName(String request)
        {
            var customers = from n in context.Customers
                            where n.FirstName.ToUpper().Contains(request.ToUpper())
                            || n.LastName.ToUpper().Contains(request.ToUpper())
                            select n;
            return customers.ToList();
        }
    }
}
