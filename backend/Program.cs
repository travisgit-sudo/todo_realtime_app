using backend.Data;
using backend.GraphQL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPooledDbContextFactory<TaskDbContext>(options =>
    options.UseSqlite("Data Source=tasks.db"));

builder.Services
    .AddGraphQLServer()
    .AddQueryType<TaskQuery>() 
    .AddMutationType<TaskMutation>() 
    .AddProjections()
    .AddFiltering()
    .AddSorting();

var app = builder.Build();

app.MapGraphQL("/graphql");

app.Run();