using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ToDoApi.DTOs;
using ToDoApi.Models;

namespace ToDoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private static List<Todo> todos = new List<Todo>();

        [HttpGet]
        public IActionResult GetAll()
        {
            var todoList = todos.Select(t => new TodoReadDto
            {
                Id = t.Id,
                Description = t.Description,
                CreatedAt = t.CreatedAt
            }).ToList();

            return Ok(todoList);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetById([FromRoute] Guid id)
        {
            var exsistingTodo = todos.FirstOrDefault(x => x.Id == id);

            if (exsistingTodo == null)
            {
                return NotFound();
            }

            var todo = new TodoReadDto
            {
                Id = exsistingTodo.Id,
                Description = exsistingTodo.Description,
                CreatedAt = exsistingTodo.CreatedAt
            };

            return Ok(todo);
        }

        [HttpPost]
        public IActionResult Create([FromBody] TodoCreateRequestDto todoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var newTodo = new Todo
            {
                Description = todoDto.Description
            };

            todos.Add(newTodo);

            return Ok(newTodo);
        }

        [HttpPut("{id:guid}")]
        public IActionResult Update([FromRoute] Guid id, TodoUpdateRequestDto todoDto)
        {
            var existingTodo = todos.FirstOrDefault(x => x.Id == id);
            if (existingTodo == null)
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            existingTodo.Description = todoDto.Description;

            var todo = new TodoReadDto
            {
                Id = existingTodo.Id,
                Description = existingTodo.Description,
                CreatedAt = existingTodo.CreatedAt
            };

            return Ok(todo);
        }


        [HttpDelete("{id:guid}")]
        public IActionResult Delete([FromRoute] Guid id)
        {
            var foundTodo = todos.FirstOrDefault(x => x.Id == id);
            if (foundTodo == null)
                return NotFound();

            todos.Remove(foundTodo);

            return NoContent();
        }
    }
}