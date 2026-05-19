using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace TaskManagement.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public string Status { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; }

        public int AssignedTo { get; set; }
        public User AssignedUser { get; set; }

        public ICollection<Comment> Comments { get; set; }
    }
}
