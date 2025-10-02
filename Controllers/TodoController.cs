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
            return Ok(todos);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetById([FromRoute] Guid id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);

            if (todo == null)
            {
                return NotFound();
            }

            return Ok(todo);
        }

        [HttpPost]
        public IActionResult Create([FromBody] TodoCreateRequestDto todoDto)
        {
            if (todoDto == null)
            {
                return BadRequest("Data is missing");
            }

            if (string.IsNullOrEmpty(todoDto.Description))
            {
                return BadRequest("Description is missing");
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

            if (string.IsNullOrEmpty(todoDto.Description))
                return BadRequest("Description is missing.");

            existingTodo.Description = todoDto.Description;

            return Ok(existingTodo);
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