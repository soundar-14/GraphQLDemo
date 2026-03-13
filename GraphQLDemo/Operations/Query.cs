using GraphQLDemo.Context;
using GraphQLDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace GraphQLDemo.Operations
{
    public class Query()
    {
        [UseFiltering]
        public IQueryable<Book> GetBooks([FromServices] QraphQLDbContext dbContext)
        {
            return dbContext.Books.AsQueryable();
        }


        [UseFiltering]
        public IQueryable<Department> GetDepartments([FromServices] QraphQLDbContext dbContext)
        {
            return dbContext.Departments.AsQueryable();
        }
    }
}