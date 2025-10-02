using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ToDoApi.DTOs
{
    public class TodoCreateRequestDto
    {
        public required String Description { get; set; }
    }
}