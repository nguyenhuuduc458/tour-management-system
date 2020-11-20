using BUS.Services;
using DTO;
using DTO.Models;
using DTO.Models.Statistical;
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
        private GITDetailServices gitDetailServices;
        private TourPriceServices tourPriceServices;
        private TourGuideServices tourGuideServices;
        private TourGuideWithGITServices tourGuideWithGITServices;
    
        private StatisticalServices()
        {
            tourServices = TourServices.getInstance();
            expenseServices = ExpenseServices.getInstance();
            gitServices = GroupInclusiveTourServices.getInstance();
            gitDetailServices = GITDetailServices.getInstance();
            tourPriceServices = TourPriceServices.getInstance();
            tourGuideServices = TourGuideServices.getInstance();
            tourGuideWithGITServices = TourGuideWithGITServices.getInstance();
        }
        public static StatisticalServices getInstance()
        {
            if (instance == null)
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
                e.GITId = git.Id;
                e.ExpenseValue = sumExpense(ex);
                e.GITIdString = git.GITId;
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

        #region TOUR
        public IEnumerable<TourStatisticalModel> getTourModel(DateTime start, DateTime end)
        {
            List<TourStatisticalModel> results = new List<TourStatisticalModel>();
            List<GroupInclusiveTour> gits = gitServices.getFromTo(start, end).ToList();
            foreach(GroupInclusiveTour git in gits)
            {
                TourStatisticalModel t = new TourStatisticalModel();
                Tour tour = tourServices.GetById(git.TourId);
                t.TourName = tour.TourName;
                t.TourId = git.TourId;
                t.NumberGITOfTour= CountGIT(gits,tour.Id);
                t.NumberCustomerOfTour = CountCustomerOfTour(start,end, tour.Id);
                t.Revenue = SumRevenue(t.NumberCustomerOfTour, tour.TourPriceId);
                t.TourIdString = tour.TourId;
                results.Add(t);
            }
            return results.GroupBy(x=>x.TourId).Select(x =>x.FirstOrDefault()).ToList();
        }

        private int CountCustomerOfTour(DateTime start, DateTime end,int id)
        {
            int count = 0;
            List<GroupInclusiveTour> gits = gitServices.getFromTo(start, end).Where(x=>x.TourId == id).ToList();
            foreach (GroupInclusiveTour git in gits)
            {
                count += CountCustomerOfGIT(git.Id);
            }
            return count;
        }

        private double SumRevenue(int numberCustomer, int tourPriceId)
        {
            //1 Giá nhiều tour => 1 tour chỉ có 1 giá nên làm cách này được
            TourPrice price = tourPriceServices.GetById(tourPriceId);
            return numberCustomer * price.Price;
        }

        private int CountCustomerOfGIT(int id)
        {
            return gitDetailServices.getByGITId(id).Count();
        }

        private int CountGIT(List<GroupInclusiveTour> gits, int id)
        {
            int count = 0;
            foreach(GroupInclusiveTour git in gits)
            {
                if (git.TourId == id)
                    count++;
            }
            return count;
        }

        public IEnumerable<GITOfTourModel> getTourDetailModel(DateTime start, DateTime end, int tourId)
        {
            List<GITOfTourModel> results = new List<GITOfTourModel>();
            List<GroupInclusiveTour> gits = gitServices.getFromTo(start,end).Where(t => t.TourId == tourId).ToList();
            foreach(GroupInclusiveTour git in gits)
            {
                GITOfTourModel g = new GITOfTourModel();
                g.GITName = git.GITName;
                g.NumberCustomerOfGit = CountCustomerOfGIT(git.Id);
                Tour t = tourServices.GetById(tourId);
                g.Revenue = SumRevenue(g.NumberCustomerOfGit, t.TourPriceId);
                g.GITIdString = git.GITId;
                results.Add(g);
            }
            return results;
        }

        #endregion

        #region TOURGUIDE
        public IEnumerable<TourGuideStatistical> getTourGuideModel(DateTime start, DateTime end)
        {
            List<TourGuideStatistical> results = new List<TourGuideStatistical>();
            //Các đoàn trong khoảng tg
            List<GroupInclusiveTour> gits = gitServices.getFromTo(start, end).ToList();
            //List nhân viên đc phân công trong khoảng thời gian
            List<TourGuide> listTG = tourGuideServices.getFromTo(start, end).ToList();
            //List phân công trong khoảng tg
            List<TourGuideWithGIT> listTGWG = new List<TourGuideWithGIT>();
            foreach (GroupInclusiveTour git in gits)
            {
                List<TourGuideWithGIT> tg = tourGuideWithGITServices.getByGITId(git.Id);
                listTGWG.AddRange(tg);
            }

            //mỗi nhân viên thì lặp 1 lần để tạo model
            foreach(TourGuide tg in listTG)
            {
                TourGuideStatistical model = new TourGuideStatistical();
                model.FirstName = tg.FirstName;
                model.LastName = tg.LastName;
                model.NumberOfGIT = listTGWG.Where(t => t.TourGuideId == tg.Id).Count();
                model.TourGuideId = tg.Id;
                model.TourGuideIdString = tg.TourGuideId;

                results.Add(model);
            }
            return results;
        }

        public IEnumerable<TourGuideDetailStatistical> getTourGuideDetailModel(DateTime start, DateTime end, int tourGuideId)
        {
            //List<TourGuideDetailStatistical> results = new List<TourGuideDetailStatistical>();
            ////Các đoàn trong khoảng tg
            //List<GroupInclusiveTour> gits = gitServices.getFromTo(start, end).ToList();
            //List<TourGuideWithGIT> listTGWG = new List<TourGuideWithGIT>();
            //foreach (GroupInclusiveTour git in gits)
            //{
            //    List<TourGuideWithGIT> tg = tourGuideWithGITServices.getByGITId(git.Id);
            //    listTGWG.AddRange(tg);
            //}
            return tourGuideServices.getStatisticalModelFromToById(start, end, tourGuideId);
        }
        #endregion

        #region INCOME
        public IEnumerable<IncomeStatistical> getIncomeModel(DateTime start, DateTime end)
        {
            List<IncomeStatistical> results = new List<IncomeStatistical>();
            //Các tour trong khoảng tg
            List<Tour> list = tourServices.getFromTo(start, end);
            foreach(Tour t in list)
            {
                IncomeStatistical model = new IncomeStatistical();
                model.TourName = t.TourName;
                model.TourId = t.Id;
                model.Revenue = SumRevenue(CountCustomerOfTour(start,end,t.Id),t.TourPriceId);
                List<Expense> ex = expenseServices.GetAllByTourId(t.Id).ToList();
                model.Expense = sumExpense(ex);
                model.Income = model.Revenue - model.Expense;
                model.TourIdString = t.TourId;
                results.Add(model);
            }
            return results;
        }
        public IEnumerable<IncomeDetailModel> getIncomeDetailModel(DateTime start, DateTime end,int tourId)
        {
            List<IncomeDetailModel> results = new List<IncomeDetailModel>();
            List<GroupInclusiveTour> gits = gitServices.getFromTo(start, end).Where(x => x.TourId == tourId).ToList();
            Tour t = tourServices.GetById(tourId);
            foreach (GroupInclusiveTour git in gits)
            {
                IncomeDetailModel ic = new IncomeDetailModel();
                ic.GITName = git.GITName;
                List<Expense> ex = expenseServices.GetAllByGITId(git.Id).ToList();
                ic.Expense = sumExpense(ex);
                ic.Revenue = SumRevenue(CountCustomerOfGIT(git.Id), t.TourPriceId);
                ic.Income = ic.Revenue - ic.Expense;
                ic.GITIdString = git.GITId;
                results.Add(ic);
            }

            return results;

        }
        #endregion
    }

}
