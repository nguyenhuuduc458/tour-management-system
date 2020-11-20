using BUS.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using DAO.Repository;
using DAO.Interface;

namespace BUS.Services
{

    public class Services<T> : IServices<T>
        where T : class
    {
        private IRepository<T> repository;

        public Services()
        {
            this.repository = new Repository<T>();
        }

        public void Delete(T entity)
        {
            repository.Delete(entity);
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            repository.DeleteRange(entities);
        }

        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return repository.Find(predicate);
        }

        public virtual IEnumerable<T> GetAll()
        {
            return repository.GetAll().ToList();
        }

        public T GetById(int id)
        {
            return repository.GetById(id);
        }

        public void Insert(T entity)
        {
            repository.Insert(entity);
        }

        public void InsertRange(IEnumerable<T> entities)
        {
            repository.InsertRange(entities);
        }

        public void Update(T entity)
        {
            repository.Update(entity);
        }

        public void UpdateTour(T entity)
        {
            repository.UpdateTour(entity);
        }
    }
}
