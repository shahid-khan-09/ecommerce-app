using ecomm.DataAccess.Repository.IRepository;
using ecomm_practice_3rd.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ecomm.DataAccess.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    { private readonly ApplicationDbContext _context;
        internal DbSet<T> dbset;
        public Repository(ApplicationDbContext context)
        {
            _context = context;
            dbset = _context.Set<T>();      //fetch specific table
        }
        public void Add(T entity)
        {
            dbset.Add(entity);   //save
        }

        public T FirstOrDefault(Expression<Func<T, bool>> filter = null,
            string includeProperties = null)
        {
            IQueryable<T> query = dbset;
            if(filter != null)
                query = query.Where(filter);
            if(includeProperties != null)  //used for multiple tables
            {
                foreach(var includeProp in includeProperties.Split(new[] {','},
                    StringSplitOptions.RemoveEmptyEntries))
                {
                    query=query.Include(includeProp);
                }
   
            }
            return query.FirstOrDefault();

        }

        public T Get(int id)
        {
            return dbset.Find(id);   //find & optimization
        }

        public IEnumerable<T> GetAll(Expression<Func<T, bool>> filter = null,     //GetAll = Display
            Func<IQueryable<T>, IOrderedQueryable<T>> orderby = null, 
            string includeProperties = null)
        {
            IQueryable<T> query = dbset;  //dbset= reference  | querable =plan   //is the way|path to fetch data from database
            if(filter !=null)
                query = query.Where(filter);  //filter   | is the query to fetch amount of data
            if(includeProperties != null)
            {
                foreach (var includeProp in includeProperties.Split(new[] {','},
                    StringSplitOptions.RemoveEmptyEntries))
                {
                    query=query.Include(includeProp);
                }
            }
            if (orderby != null)    //orderby= sorting  | if null then exit _ else goto sorting.
                return orderby(query).ToList();     //send query into sorting function
            return query.ToList();    //sorted data insert into a list
        }

        public void Remove(int id)
        {
            dbset.Remove(Get(id));   //find id for delete
        }

        public void Remove(T entity)
        {
            dbset.Remove(entity);    //remove specific record
        }

        public void RemoveRange(IEnumerable<T> entities)
        {
            dbset.RemoveRange(entities);    //remove multiple record
        }

        public void Update(T entity)
        {
            _context.ChangeTracker.Clear();
            dbset.Update(entity);  //update
        }

    }
}
