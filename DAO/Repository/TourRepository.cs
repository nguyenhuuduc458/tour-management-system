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
    public class TourRepository : Repository<Tour>
    {
        public TourRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }

        public IEnumerable<TourModel> getModel()
        {
            var result = from t in context.Tours
                         join tp in context.TourPrices
                         on t.TourPriceId equals tp.TourPriceId
                         join tt in context.TourTypes
                         on t.TourTypeId equals tt.Id
                         select new TourModel
                         {
                             Id = t.Id,
                             TourId = t.TourId,
                             TourTypeId = tt.TourTypeId,
                             TourName = t.TourName,
                             TourFeature = t.TourFeature,
                             TourDep = t.TourDep,
                             TourDes = t.TourDes,
                             TourPriceId = t.TourPriceId,
                             TourPrice = tp.Price,
                             TourTypeName = tt.TourTypeName,
                             TourTypeIdInt = t.TourTypeId,
                             //TourPriceString = FormatMoney.format(tp.Price)
                         };
            return result.ToList();
        } 
        public int GetIdFromTourId(string tourId)
        {
            var result = from t in context.Tours
                         where t.TourId == tourId
                         select t;
            return result.Single().Id;
        }

        public List<Tour> GetIdFromTourId(DateTime start, DateTime end)
        {
            var result = from t in context.Tours
                         join git in context.GroupInclusiveTours
                         on t.Id equals git.TourId
                         where git.StartDate >= start && git.EndDate <= end
                         select t;
            return result.GroupBy(x => x.Id).Select(x => x.FirstOrDefault()).ToList(); 
        }

        public string GetTourIdFromId(int id)
        {
            var result = from t in context.Tours
                         where t.Id == id
                         select t;
            return result.Single().TourId;
        }
    }
}
