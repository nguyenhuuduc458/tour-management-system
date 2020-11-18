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
using BUS.Services;
using DTO.Models;

namespace BUS.Services
{ 
    public class ExpenseServices : Services<Expense>, IExpenseServices
    {
        private static ExpenseServices instance;
        private ExpenseRepository expenseRepository;

        private ExpenseServices() : base()
        {
            expenseRepository = new ExpenseRepository();
        }

        public static ExpenseServices getInstance()
        {
            if(instance == null)
            {
                instance = new ExpenseServices();
            }
            return instance;
        }
        public IEnumerable<Expense> GetAllByGITId(int id)
        {
            return expenseRepository.GetAllByGITId(id);
        }
        public double GetSumValueByETIdAndGITId(int ETId, int GITId)
        {
            return expenseRepository.GetSumValueByETIdAndGITId(ETId, GITId);
        }
        public double GetSumValueByGITId(int ETId, int GITId)
        {
            return expenseRepository.GetSumValueByGITId(ETId, GITId);
        }
        public IEnumerable<Expense> GetAllByIdAndGITId(int id, int gitid)
        {
            return expenseRepository.GetAllByIdAndGITId(id, gitid);
        }
        public IEnumerable<ExpenseModel> GetModelByIdAndGITId(int id, int gitid)
        {
            return expenseRepository.GetModelByIdAndGITId(id, gitid);
        }
        public IEnumerable<ExpenseModel> GetModelByGITId(int gitId)
        {
            return expenseRepository.GetModelByGITId(gitId);
        }
        public Expense GetByETIdAndGITId(int ETId, int GITId)
        {
            return expenseRepository.GetByETIdAndGITId(ETId, GITId);
        }
        public IEnumerable<Expense> GetAllByTourId(int id)
        {
            return expenseRepository.GetAllByTourId(id);
        }
    }
}
