using DAO.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using System.Data.Entity;
using DTO;

namespace DAO.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected DbContext Context;
        public Repository()
        {
            //Context = context;
            Context = new TourManagementEntities();
        }
        public void Delete(T entity)
        {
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

        public T GetById(Expression<Func<T, bool>> predicate)
        {
            return Context.Set<T>().Where(predicate).FirstOrDefault();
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
            Context.Set<T>().Attach(entity);
            Context.Entry(entity).State = EntityState.Modified;
            Complete();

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
