using GraphQLDemo.Models;

namespace GraphQLDemo.Operations
{
    public class Subscription
    {
        [Subscribe]
        public Book BookAdded([EventMessage] Book book)
        {
            return book;
        }

        [Subscribe]
        public Department DepartmentAdded([EventMessage] Department department)
        {
            return department;
        }
    }
}
