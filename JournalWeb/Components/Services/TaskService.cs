using JournalWeb.Data;
using JournalWeb.Data.Table;
using Microsoft.EntityFrameworkCore;

namespace JournalWeb.Components.Services;

public class TaskService(IDbContextFactory<ApplicationDbContext> contextFactory) {
    public IList<TodoTask> GetTaskByUser(string? userId) {
        var context = contextFactory.CreateDbContext();
        return context.Tasks/*
            .Include(t => t.DeltaTimesList)
            .Include(t => t.TaskCategory)*/
            .Where(t => t.CreatorId == userId && t.Active).ToList();
    }
     
    public void CreateTask(TodoTask taskModel) {
        var context = contextFactory.CreateDbContext();
        taskModel.Active = true;
        taskModel.CreateDate = DateTime.Now;
        context.Tasks.Add(taskModel);
        context.SaveChanges();
    }

    public void UpdateTask(TodoTask taskModel) {
        var context = contextFactory.CreateDbContext();
        context.Tasks.Update(taskModel);
        context.SaveChanges();
    }
    
    public void DeleteTask(TodoTask taskModel) {
        var context = contextFactory.CreateDbContext();
        taskModel.Active = false;
        context.Tasks.Update(taskModel);
        context.SaveChanges();
    }

    public void ToggleTracker(TodoTask taskModel, string userId) {
        var context = contextFactory.CreateDbContext();
        
        /*
        taskModel.IsTracking = !taskModel.IsTracking;
        */

        /*if (taskModel.IsTracking) {
            taskModel.DeltaTimesList.Add(new DeltaTimes() {
                StartDate = DateTime.Now,
                CreatorId = userId
            });
        }
        else {
            foreach (var deltaTime in taskModel.DeltaTimesList.Where(dt => dt.EndDate == null)) {
                deltaTime.EndDate = DateTime.Now;
            }  
            context.DeltaTimes.UpdateRange(taskModel.DeltaTimesList);
        }*/

        context.Tasks.Update(taskModel);
        context.SaveChanges();
    }
}