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

namespace BUS.Services
{ 
    public class GITTypeServices : Services<GITType>
    {
        private static GITTypeServices instance;
        private GITTypeRepository gitTypeRepository;

        private GITTypeServices() : base()
        {
            gitTypeRepository = new GITTypeRepository();
        }

        public static GITTypeServices getInstance()
        {
            if(instance == null)
            {
                instance = new GITTypeServices();
            }
            return instance;
        }
        public int GetIdFromName(string name)
        {
            return gitTypeRepository.GetIdFromName(name);
        }
        public IEnumerable<GITType> searchName(string request)
        {
            return gitTypeRepository.GetAll()
                                     .Where(x => x.GITTypeName.ToUpper().Contains(request.ToUpper())
                                     || x.GITTypeId.ToUpper().Contains(request.ToUpper())).ToList();
        }
    }
}
