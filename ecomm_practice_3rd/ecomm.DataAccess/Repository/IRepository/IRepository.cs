using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ecomm.DataAccess.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        void Add(T entity);
        void Update(T entity);
        T Get(int id);
        IEnumerable<T> GetAll(Expression<Func<T,bool>> filter=null, //filter
            Func<IQueryable<T>,IOrderedQueryable<T>> orderby=null,   //sorting
            string includeProperties=null);   //category,covertype
        T FirstOrDefault(Expression<Func<T, bool>> filter = null,
            string includeProperties = null);   //like eagerloading  | both line of code fetch data for display
        void Remove(int id);
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);
    }
}
