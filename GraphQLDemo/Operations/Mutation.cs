using GraphQLDemo.Context;
using GraphQLDemo.Models;
using HotChocolate.Subscriptions;

namespace GraphQLDemo.Operations
{
    public class Mutation()
    {
        public Book AddBook(Book book, [Service] ITopicEventSender sender)
        {
            using var dbContext = new QraphQLDbContext();
            dbContext.Books.Add(book);
            dbContext.SaveChanges();

            sender.SendAsync(nameof(Subscription.BookAdded), book);


            return book;
        }

        public Department AddDepartment(Department department, [Service] ITopicEventSender sender)
        {
            using var dbContext = new QraphQLDbContext();
            dbContext.Departments.Add(department);
            dbContext.SaveChanges();

            sender.SendAsync(nameof(Subscription.BookAdded), department);
            return department;
        }
    }
}
