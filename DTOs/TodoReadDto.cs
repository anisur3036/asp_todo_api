using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ToDoApi.DTOs
{
    public class TodoReadDto
    {
        public Guid Id { get; set; }
        public required String Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}