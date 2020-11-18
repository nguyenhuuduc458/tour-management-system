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
using DTO.Models;

namespace BUS.Services
{ 
    public class TourGuideWithGITServices : Services<TourGuideWithGIT>, ITourGuideWithGITServices
    {
        private static TourGuideWithGITServices instance;
        private TourGuideWithGITRepository tourGuideWithGITRepository;
        private GroupInclusiveTourRepository gitRepository;

        private TourGuideWithGITServices() : base()
        {
            tourGuideWithGITRepository = new TourGuideWithGITRepository();
            gitRepository = new GroupInclusiveTourRepository();
        }

        public static TourGuideWithGITServices getInstance()
        {
            if(instance == null)
            {
                instance = new TourGuideWithGITServices();
            }
            return instance;
        }

        public List<TourGuideWithGITModel> getByTourGuideId(int id)
        {
            return tourGuideWithGITRepository.getByTourGuideId(id);
        }

        public IEnumerable<TourGuideWithGITModel> search(string text)
        {
            return tourGuideWithGITRepository.search(text);
        }

        public List<TourGuideWithGIT> getByGITId(int id)
        {
            return tourGuideWithGITRepository.getGetByGITid(id);
        }

        public int checkValidateForTourGuideWithGIT(int tourGuideId, int gitId)
        {
            DateTime now = DateTime.Now;
            GroupInclusiveTour git = gitRepository.GetById(gitId);   
            //Nên lấy git có (dateStart <= now && dateEnd >= now) || dateStart >= now để giảm bớt tgian lọc
            List<TourGuideWithGITModel> list = tourGuideWithGITRepository.getByTourGuideId(tourGuideId);
            foreach(TourGuideWithGITModel t in list)
            {
                if(gitId != t.GITId)
                {
                    GroupInclusiveTour old = gitRepository.GetById(t.GITId);
                    if ((git.StartDate > old.StartDate && git.StartDate < old.EndDate) || (git.EndDate > old.StartDate && git.EndDate < old.EndDate))
                        return old.Id;
                }
            }
            return git.Id;
        }
    }
}
