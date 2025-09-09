using backend.Data;
using backend.Models;
using HotChocolate;
using System.Threading.Tasks;

namespace backend.GraphQL
{
    public class TaskMutation
    {
        [UseDbContext(typeof(TaskDbContext))]
        public async Task<TaskItem> CreateTask(string title, string description, [ScopedService] TaskDbContext context)
        {
            var task = new TaskItem { Title = title, Description = description };
            context.Tasks.Add(task);
            await context.SaveChangesAsync();
            return task;
        }

        [UseDbContext(typeof(TaskDbContext))]
        public async Task<TaskItem> UpdateTaskStatus(int id, string status, [ScopedService] TaskDbContext context)
        {
            var task = await context.Tasks.FindAsync(id);
            if (task == null) return null;
            task.Status = status;
            await context.SaveChangesAsync();
            return task;
        }
    }
}