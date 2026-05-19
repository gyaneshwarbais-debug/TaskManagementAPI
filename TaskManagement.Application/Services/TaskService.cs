using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Interfaces.Repositories;
using TaskManagement.Application.Interfaces.Services;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Services
{

    public class TaskService : ITaskService
    {
        private readonly IGenericRepository<TaskItem> _taskRepository;
        private readonly ITaskRepository _taskDetailsRepository;
        public TaskService(
           IGenericRepository<TaskItem> taskRepository, ITaskRepository taskDetailsRepository)
        {
            _taskRepository = taskRepository;
            _taskDetailsRepository = taskDetailsRepository;
        }
        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            //var tasks = await _taskRepository.GetAllAsync();
            var tasks = await _taskDetailsRepository.GetAllTasksWithDetailsAsync();

            return tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,

                ProjectName = t.Project != null
                    ? t.Project.Name
                    : "",

                AssignedUserName = t.AssignedUser != null
                    ? t.AssignedUser.Name
                    : ""
            });
        }

        public async Task CreateTaskAsync(CreateTaskDto dto)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                ProjectId = dto.ProjectId,
                AssignedTo = dto.AssignedTo
            };

            await _taskRepository.AddAsync(task);
        }
    }
}
