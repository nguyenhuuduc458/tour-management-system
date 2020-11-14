using DAO.Interface;
using DTO;
using DTO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utils;

namespace DAO.Repository
{
    public class TourPriceRepository : Repository<TourPrice>
    {
        public TourPriceRepository() : base() { }
        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }

        public IEnumerable<TourPriceModel> getModel()
        {
            var result = from tp in context.TourPrices
                         select new TourPriceModel
                         {
                             EndDate = tp.EndDate,
                             StartDate = tp.StartDate,
                             Price = tp.Price,
                             PriceString = FormatMoney.format(tp.Price),
                             TourPriceId = tp.TourPriceId
                         };
            return result.ToList();
        }
    }
}
