using backend.Data;
using backend.Models;
using HotChocolate;
using System.Linq;

namespace backend.GraphQL
{
    public class TaskQuery
    {
        [UseDbContext(typeof(TaskDbContext))]
        public IQueryable<TaskItem> GetAllTasks([ScopedService] TaskDbContext context)
        {
            return context.Tasks;
        }
    }
}