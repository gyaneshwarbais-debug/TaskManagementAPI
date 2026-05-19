using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Domain.Entities
{
    public class Comment
    {
        public int Id { get; set; }
        public string CommentText { get; set; }

        public int TaskId { get; set; }
        public TaskItem Task { get; set; }

        public int CreatedBy { get; set; }
        public User User { get; set; }

        public DateTime CreatedDate { get; set; }

        //public string Text { get; set; }
        //public int TaskItemId { get; set; }
        //public TaskItem TaskItem { get; set; }
        //public DateTime CreatedAt { get; set; }
    }
}
