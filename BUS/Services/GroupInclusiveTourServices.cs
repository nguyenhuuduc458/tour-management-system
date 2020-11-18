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
    public class GroupInclusiveTourServices : Services<GroupInclusiveTour>, IGroupInclusiveTourServices
    {
        private static GroupInclusiveTourServices instance;
        private GroupInclusiveTourRepository groupInclusiveTourRepository;

        private GroupInclusiveTourServices() : base()
        {
            groupInclusiveTourRepository = new GroupInclusiveTourRepository();
        }

        public static GroupInclusiveTourServices getInstance()
        {
            if(instance == null)
            {
                instance = new GroupInclusiveTourServices();
            }
            return instance;
        }
        public bool isGITIDExist(string gitID)
        {
            return groupInclusiveTourRepository.isGITIDExist(gitID);
        }
        public IEnumerable<GroupInclusiveTour> SearchByName(string name)
        {
            return groupInclusiveTourRepository.SearchByName(name);
        }
        public IEnumerable<GITModel> SearchModelByName(string name)
        {
            return groupInclusiveTourRepository.SearchModelByName(name);
        }
        public IEnumerable<GITModel> getModel()
        {
            return groupInclusiveTourRepository.getModel().ToList();
        }

        public IEnumerable<GroupInclusiveTour> getFromTo(DateTime start, DateTime end)
        {
            return groupInclusiveTourRepository.getFromTo(start, end);
        }

        public IEnumerable<GroupInclusiveTour> GetByTourId(int tourId)
        {
            return groupInclusiveTourRepository.GetByTourId(tourId);
        }
    }
}
