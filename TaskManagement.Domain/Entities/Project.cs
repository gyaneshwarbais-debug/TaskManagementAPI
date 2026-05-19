using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Domain.Entities
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public int ManagerId { get; set; }
        public User Manager { get; set; }

        public ICollection<TaskItem> Tasks { get; set; }
    }
}
