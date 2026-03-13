namespace GraphQLDemo.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }

        public string TotalPages { get; set; }

        public int DepartmentId { get; set; }
    }
}
