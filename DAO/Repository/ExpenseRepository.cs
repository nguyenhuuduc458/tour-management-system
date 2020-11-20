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
    public class ExpenseRepository : Repository<Expense>
    {
        public ExpenseRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }
        public IEnumerable<Expense> GetAllByGITId(int id)
        {
            var result = from e in context.Expenses
                         where e.GITId == id
                         select e;
            return result.ToList();
        }
        public double GetSumValueByGITId(int ETId, int GITId)
        {
            var result = from e in context.Expenses
                         where (e.GITId == GITId)
                         select e.Value;
            return result.Sum();
        }
        public double GetSumValueByETIdAndGITId(int ETId, int GITId)
        {
            var result = from e in context.Expenses
                         where (e.ExpenseTypeId == ETId
                         && e.GITId == GITId)
                         select e.Value;
            return result.Sum();
        }
        public IEnumerable<ExpenseModel> GetModelByIdAndGITId(int id, int gitid)
        {
            var result = from e in context.Expenses
                         join et in context.ExpenseTypes
                         on e.ExpenseTypeId equals et.Id
                         join git in context.GroupInclusiveTours
                         on e.GITId equals git.Id
                         where (e.ExpenseId.ToString().Contains(id.ToString())
                         && e.GITId == gitid)
                         select new ExpenseModel
                         {
                             ExpenseId = e.ExpenseId,
                             Value = e.Value,
                             ExpenseTypeId = e.ExpenseTypeId,
                             GITId = e.GITId,
                             ExpenseTypeName = et.ExpenseTypeName,
                             ExpenseTypeId_String = et.ExpenseTypeId,
                             GroupInclusiveTour = git,
                             ExpenseType = et
                             //ValueString = FormatMoney.format(e.Value)
                         };
            return result.ToList();
        }
        public IEnumerable<Expense> GetAllByIdAndGITId(int id, int gitid)
        {
            var result = from e in context.Expenses
                         //join et in context.ExpenseTypes
                         //on e.ExpenseTypeId equals et.Id
                         where (e.ExpenseId.ToString().Contains(id.ToString())
                         && e.GITId == gitid)
                         //select new ExpenseModel
                         //{
                         //    ExpenseId = e.ExpenseId,
                         //    Value = e.Value,
                         //    ExpenseTypeId = e.ExpenseTypeId,
                         //    GITId = e.GITId,
                         //    ExpenseTypeName = et.ExpenseTypeName
                         //    //ValueString = FormatMoney.format(e.Value)
                         //};
                         select e;
            return result.ToList();
        }

        public IEnumerable<Expense> GetAllByTourId(int id)
        {
            var result = from e in context.Expenses
                         join git in context.GroupInclusiveTours
                         on e.GITId equals git.Id
                         where git.TourId == id
                         select e;
            return result;
        }

        public IEnumerable<ExpenseModel> GetModelByGITId(int gitid)
        {
            var result = from e in context.Expenses
                         join et in context.ExpenseTypes
                         on e.ExpenseTypeId equals et.Id
                         join git in context.GroupInclusiveTours
                         on e.GITId equals git.Id
                         where (/*e.ExpenseId.ToString().Contains(gitid.ToString())*/
                                e.GITId == gitid)
                        //  where (/*e.ExpenseId.ToString().Contains(gitid.ToString())
                        //  &&*/ e.GITId == gitid)
                         select new ExpenseModel
                         {
                             ExpenseId = e.ExpenseId,
                             Value = e.Value,
                             ExpenseTypeId = e.ExpenseTypeId,
                             GITId = e.GITId,
                             ExpenseTypeName = et.ExpenseTypeName,
                             ExpenseTypeId_String = et.ExpenseTypeId,
                             GroupInclusiveTour = git,
                             ExpenseType = et,
                             
                             //ValueString = FormatMoney.format(e.Value)
                         };
            return result.ToList();
        }
        public Expense GetByETIdAndGITId(int ETId, int GITId)
        {
            var result = from e in context.Expenses
                         where e.ExpenseTypeId == ETId
                         && e.GITId == GITId
                         select e;
            return result.FirstOrDefault();
        }
    }
}
