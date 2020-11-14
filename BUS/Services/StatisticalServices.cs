using BUS.Services;
using DTO;
using DTO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utils;

namespace BUS.Services
{
    public class StatisticalServices
    {
        private static StatisticalServices instance;

        private TourServices tourServices;
        private ExpenseServices expenseServices;
        private GroupInclusiveTourServices gitServices;
    
        private StatisticalServices()
        {
            tourServices = TourServices.getInstance();
            expenseServices = ExpenseServices.getInstance();
            gitServices = GroupInclusiveTourServices.getInstance();
        }
        public static StatisticalServices getInstance()
        {
            if (instance != null)
            {
                instance = new StatisticalServices();
            }

            return instance;
        }

        #region EXPENSE
        public IEnumerable<ExpenseStatisticalModel> getExpenseModel(DateTime start,DateTime end)
        {
            List<ExpenseStatisticalModel> results = new List<ExpenseStatisticalModel>();
            List<GroupInclusiveTour> gits = gitServices.getFromTo(start, end).ToList();
            foreach(GroupInclusiveTour git in gits)
            {
                List<Expense> ex = expenseServices.GetAllByGITId(git.Id).ToList();
                ExpenseStatisticalModel e = new ExpenseStatisticalModel();
                e.GITName = git.GITName;
                e.ExpenseValue = sumExpense(ex);
                e.ExpenseValueString = FormatMoney.format(e.ExpenseValue);
                e.toString();
                results.Add(e);
            }
            return results; 
        }

        private double sumExpense(List<Expense> ex)
        {
            double sum = 0;
            foreach(Expense item in ex)
            {
                sum += item.Value;
            }
            return sum;
        }

        public IEnumerable<ExpenseModel> getExpenseDetailModel(int gitId)
        {
            return expenseServices.GetModelByGITId(gitId);
        }
        #endregion
    }

}
