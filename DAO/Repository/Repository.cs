using DAO.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using System.Data.Entity;
using DTO;
using System.Data.Entity.Migrations;

namespace DAO.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected static DbContext Context;

        public Repository()
        {
            Context = new TourManagementEntities();
        }

        public void Delete(T entity)
        {
            Context.Set<T>().Attach(entity);
            Context.Set<T>().Remove(entity);
            Complete();
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            Context.Set<T>().RemoveRange(entities);
            Complete();
        }

        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return Context.Set<T>().Where(predicate);
        }

        public IEnumerable<T> GetAll()
        {
            return Context.Set<T>();
        }

        public T GetById(int id)
        {
            return Context.Set<T>().Find(id);
        }

        public void Insert(T entity)
        {
            Context.Set<T>().Add(entity);
            Complete();
        }

        public void InsertRange(IEnumerable<T> entities)
        {
            Context.Set<T>().AddRange(entities);
            Complete();

        }

        public void Update(T entity)
        {
            //Context.Entry(entity).State = EntityState.Modified;
            Context.Set<T>().AddOrUpdate(entity);
            Complete();
        }

        public void UpdateTour(T entity)
        {
            Context.Set<T>().Attach(entity);
            Context.Entry(entity).State = EntityState.Modified;
            //Context.Set<T>().AddOrUpdate(entity);
        }

        public int Complete()
        {
            return Context.SaveChanges();
        }

        public void Dispose()
        {
            Context.Dispose();
        }
    }
}
