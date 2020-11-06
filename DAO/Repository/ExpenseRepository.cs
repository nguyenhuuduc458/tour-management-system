using DAO.Interface;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public double GetSumValueByETIdAndGITId(int ETId, int GITId)
        {
            var result = from e in context.Expenses
                         where (e.ExpenseTypeId == ETId
                         && e.GITId == GITId)
                         select e.Value;
            return result.Sum();
        }
        public IEnumerable<Expense> GetAllByIdAndGITId(int id, int gitid)
        {
            var result = from e in context.Expenses
                         where (e.ExpenseId.ToString().Contains(id.ToString())
                         && e.GITId == gitid)
                         select e;
            return result.ToList();
        }
    }
}
