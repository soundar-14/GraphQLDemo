using GraphQLDemo.Context;
using GraphQLDemo.Operations;
using Microsoft.EntityFrameworkCore;

namespace GraphQLDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            builder.Services.AddDbContext<QraphQLDbContext>();

            builder.Services
                .AddGraphQLServer()
                .AddQueryType<Query>()
                .AddFiltering()
                .AddMutationType<Mutation>()
                .AddSubscriptionType<Subscription>()
                .AddInMemorySubscriptions();


            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseAuthorization();

            app.UseWebSockets();

            app.MapGraphQL();

            app.Run();
        }
    }
}
