using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Enums;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Extensions;
using MediatR;

namespace EMS.APPLICATION.Features.Task.Queries
{
    public record GetAllTasksQuery(int pageNumber, int pageSize, string searchTerm, List<StatusOfTask> statusOfTask, string sortOrder) : IRequest<Result<PaginatedList<TaskGetDto>>>;

    public class GetAllTasksQueryHandler(ITaskRepository taskRepository) : IRequestHandler<GetAllTasksQuery, Result<PaginatedList<TaskGetDto>>>
    {
        public async Task<Result<PaginatedList<TaskGetDto>>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
        {
            var result = await taskRepository.GetAllTasksAsync(request.pageNumber, request.pageSize, request.searchTerm, request.statusOfTask, request.sortOrder);

            var taskDtos = result.Items.Select(task => new TaskGetDto
            {
                Id = task.Id,
                Name = task.Name,
                Description = task.Description,
                StartDate = task.StartDate,
                EndDate = task.EndDate,
                Status = task.Status
            }).ToList();

            var paginatedResult = new PaginatedList<TaskGetDto>(taskDtos, result.TotalItems, result.PageIndex, request.pageSize);

            return Result<PaginatedList<TaskGetDto>>.Success(paginatedResult);
        }
    }
}