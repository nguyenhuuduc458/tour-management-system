using DAO.Interface;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Repository
{
    public class GITDetailRepository : Repository<GITDetail>
    {
        public GITDetailRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }
        public IEnumerable<GITDetail> getCustomerIDfromGITID(int gitID)
        {
            //var result = from c in context.Customers
            //             join g in (from tmp in context.GITDetails
            //                        where tmp.GITId == gitID
            //                        select tmp)
            //             on c.CustomerId equals g.CustomerId
            //             select new Customer
            //             {
            //                 CustomerId = c.CustomerId,

            //             };
            var result = from c in context.GITDetails
                         where c.GITId == gitID
                         select c;
            return result.ToList();
        }

        public IEnumerable<GITDetail> getByGITId(int id)
        {
            var results = from g in context.GITDetails
                          where g.GITId == id
                          select g;
            return results;
        }
    }
}
