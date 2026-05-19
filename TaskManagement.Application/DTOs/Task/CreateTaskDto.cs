using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Application.DTOs.Task
{
    public class CreateTaskDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public int ProjectId { get; set; }

        public int AssignedTo { get; set; }
    }
}
