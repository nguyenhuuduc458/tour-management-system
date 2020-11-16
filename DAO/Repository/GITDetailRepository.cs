using DAO.Interface;
using DTO;
using DTO.Models;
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
        public bool isExists(int gitID, int customerId)
        {
            var result = from g in context.GITDetails
                         where g.CustomerId == customerId
                         && g.GITId == gitID
                         select g;
            return result.FirstOrDefault() == null?false:true;
        }
        public IEnumerable<GITDetailModel> searchCustomerIDfromGITID(int gitID, string value)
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
                         && c.Customer.CustomerId.Contains(value)
                         select new GITDetailModel
                         {
                             Id = c.Id,
                             CustomerId = c.Customer.CustomerId,
                             Note = c.Note
                         };
            return result.ToList();
        }
        public IEnumerable<GITDetailModel> getCustomerIDfromGITID(int gitID)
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
                         select new GITDetailModel
                         {
                             Id = c.Id,
                             CustomerId = c.Customer.CustomerId,
                             Note = c.Note
                         };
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
