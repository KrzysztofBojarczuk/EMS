using EMS.CORE.Entities;
using EMS.CORE.Enums;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Data;
using EMS.INFRASTRUCTURE.Extensions;
using Microsoft.EntityFrameworkCore;

namespace EMS.INFRASTRUCTURE.Repositories
{
    public class TaskRepository(AppDbContext dbContext) : ITaskRepository
    {
        public async Task<TaskEntity> AddTaskAsync(TaskEntity entity, List<Guid> EmployeeListIds, List<Guid> VehicleIds)
        {
            entity.Id = Guid.NewGuid();
            entity.StartDate = entity.StartDate.ToLocalTime();
            entity.EndDate = entity.EndDate.ToLocalTime();

            var employeeLists = await dbContext.EmployeeLists.Where(x => EmployeeListIds.Contains(x.Id)).Include(x => x.EmployeesEntities).ToListAsync();

            foreach (var employeeList in employeeLists)
            {
                employeeList.TaskId = entity.Id;
            }

            var vehicles = await dbContext.Vehicles.Where(x => VehicleIds.Contains(x.Id)).ToListAsync();

            foreach (var vehicle in vehicles)
            {
                vehicle.TaskId = entity.Id;
            }

            dbContext.Tasks.Add(entity);

            await dbContext.SaveChangesAsync();

            return entity;
        }

        public async Task<TaskEntity> GetUserTaskByIdAsync(Guid taskId, string appUserId)
        {
            return await dbContext.Tasks.Include(x => x.AddressEntity).Include(x => x.EmployeeListsEntities).ThenInclude(x => x.EmployeesEntities).Include(x => x.VehicleEntities).FirstOrDefaultAsync(x => x.Id == taskId && x.AppUserId == appUserId);
        }

        public async Task<PaginatedList<TaskEntity>> GetUserTasksAsync(string appUserId, int pageNumber, int pageSize, string searchTerm, List<StatusOfTask> statusOfTask, string sortOrder)
        {
            var query = dbContext.Tasks.Include(x => x.AddressEntity).Include(x => x.EmployeeListsEntities).ThenInclude(x => x.EmployeesEntities).Include(x => x.VehicleEntities)
                                       .Where(x => x.AppUserId == appUserId);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(x => x.Name.ToLower().Contains(searchTerm.ToLower())
                                      || x.Description.ToLower().Contains(searchTerm.ToLower()));
            }

            if (statusOfTask != null && statusOfTask.Any())
            {
                query = query.Where(x => statusOfTask.Contains(x.Status));
            }

            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "start_asc":
                        query = query.OrderBy(x => x.StartDate);
                        break;
                    case "start_desc":
                        query = query.OrderByDescending(x => x.StartDate);
                        break;
                    case "end_asc":
                        query = query.OrderBy(x => x.EndDate);
                        break;
                    case "end_desc":
                        query = query.OrderByDescending(x => x.EndDate);
                        break;
                    default:
                        query = query.OrderByDescending(x => x.EndDate);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(x => x.EndDate);
            }

            return await PaginatedList<TaskEntity>.CreateAsync(query, pageNumber, pageSize);
        }

        public async Task<PaginatedList<TaskEntity>> GetAllTasksAsync(int pageNumber, int pageSize, string searchTerm, List<StatusOfTask> statusOfTask, string sortOrder)
        {
            var query = dbContext.Tasks.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(x => x.Name.ToLower().Contains(searchTerm.ToLower()));
            }

            if (statusOfTask != null && statusOfTask.Any())
            {
                query = query.Where(x => statusOfTask.Contains(x.Status));
            }

            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "start_asc":
                        query = query.OrderBy(x => x.StartDate);
                        break;
                    case "start_desc":
                        query = query.OrderByDescending(x => x.StartDate);
                        break;
                    case "end_asc":
                        query = query.OrderBy(x => x.EndDate);
                        break;
                    case "end_desc":
                        query = query.OrderByDescending(x => x.EndDate);
                        break;
                    default:
                        query = query.OrderByDescending(x => x.EndDate);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(x => x.EndDate);
            }

            return await PaginatedList<TaskEntity>.CreateAsync(query, pageNumber, pageSize);
        }

        public async Task<TaskEntity> UpdateTaskAsync(Guid id, string appUserId, TaskEntity entity, List<Guid> employeeListIds, List<Guid> vehicleIds)
        {
            var task = await dbContext.Tasks.Include(x => x.AddressEntity).Include(x => x.EmployeeListsEntities).Include(x => x.VehicleEntities).FirstOrDefaultAsync(x => x.Id == id && x.AppUserId == appUserId);

            if (task is not null)
            {
                task.Name = entity.Name;
                task.Description = entity.Description;
                task.StartDate = entity.StartDate.ToLocalTime();
                task.EndDate = entity.EndDate.ToLocalTime();
                task.AddressId = entity.AddressId;

                task.EmployeeListsEntities.Clear();

                var employeeLists = await dbContext.EmployeeLists.Where(x => employeeListIds.Contains(x.Id)).ToListAsync();

                foreach (var employeeList in employeeLists)
                {
                    task.EmployeeListsEntities.Add(employeeList);
                }

                task.VehicleEntities.Clear();

                var vehicles = await dbContext.Vehicles.Where(x => vehicleIds.Contains(x.Id)).ToListAsync();

                foreach (var vehicle in vehicles)
                {
                    task.VehicleEntities.Add(vehicle);
                }

                await dbContext.SaveChangesAsync();

                return task;
            }

            return entity;
        }

        public async Task<bool> UpdateTaskStatusAsync(Guid taskId, string appUserId, StatusOfTask newStatus)
        {
            var task = await dbContext.Tasks.FirstOrDefaultAsync(x => x.Id == taskId && x.AppUserId == appUserId);

            if (task is not null)
            {
                var employeeLists = await dbContext.EmployeeLists.Where(x => x.TaskId == taskId && x.AppUserId == appUserId).ToListAsync();

                foreach (var employeeList in employeeLists)
                {
                    employeeList.TaskId = null;
                }

                var vehicles = await dbContext.Vehicles.Where(x => x.TaskId == taskId && x.AppUserId == appUserId).ToListAsync();

                foreach (var vehicle in vehicles)
                {
                    vehicle.TaskId = null;
                }

                task.Status = newStatus;

                return await dbContext.SaveChangesAsync() > 0;
            }

            return false;
        }

        public async Task<bool> DeleteTaskAsync(Guid taskId, string appUserId)
        {
            var task = await dbContext.Tasks.FirstOrDefaultAsync(x => x.Id == taskId && x.AppUserId == appUserId);

            if (task is not null)
            {
                var employeeLists = await dbContext.EmployeeLists.Where(x => x.TaskId == taskId && x.AppUserId == appUserId).ToListAsync();

                foreach (var employeeList in employeeLists)
                {
                    employeeList.TaskId = null;
                }

                var vehicles = await dbContext.Vehicles.Where(x => x.TaskId == taskId && x.AppUserId == appUserId).ToListAsync();

                foreach (var vehicle in vehicles)
                {
                    vehicle.TaskId = null;
                }

                dbContext.Tasks.Remove(task);

                return await dbContext.SaveChangesAsync() > 0;
            }

            return false;
        }
    }
}