using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ToDoApi.DTOs
{
    public class TodoCreateRequestDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "Description at least 3 characters long.")]
        [MaxLength(255, ErrorMessage = "Description cannot be over 255 characters.")]
        public String Description { get; set; } = string.Empty;
    }
}