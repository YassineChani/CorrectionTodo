using CorrectionTodo.Mappers;
using CorrectionTodo.Models;
using CorrectionTodo.ViewModels.Todo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;

namespace CorrectionTodo.Controllers
{
    public class TodosController : Controller
    {
        // READ
        public IActionResult Index()
        {
            List<Todo> todos = new();

            var data = HttpContext.Session.GetString("todos");
            if (data != null)
                todos = JsonSerializer.Deserialize<List<Todo>>(data);

            return View(todos);
        }

        // CREATE - GET
        public IActionResult Add()
        {
            return View();
        }

        // CREATE - POST
        [HttpPost]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            List<Todo> todos = new();
            var data = HttpContext.Session.GetString("todos");

            if (data != null)
                todos = JsonSerializer.Deserialize<List<Todo>>(data);

            TodoMapper mapper = new TodoMapper();
            Todo todo = mapper.GetTodoFromTodoAddVM(vm);

            todo.Id = todos.Count == 0 ? 1 : todos.Max(t => t.Id) + 1;

            todos.Add(todo);

            HttpContext.Session.SetString("todos", JsonSerializer.Serialize(todos));

            return RedirectToAction(nameof(Index));
        }

        // UPDATE - GET
        public IActionResult Edit(int id)
        {
            var data = HttpContext.Session.GetString("todos");
            if (data == null)
                return RedirectToAction(nameof(Index));

            List<Todo> todos = JsonSerializer.Deserialize<List<Todo>>(data);
            Todo todo = todos.FirstOrDefault(t => t.Id == id);

            if (todo == null)
                return RedirectToAction(nameof(Index));

            TodoEditVM vm = new TodoEditVM
            {
                Id = todo.Id,
                Libelle = todo.Libelle,
                Description = todo.Description,
                State = todo.State
            };

            return View(vm);
        }

        // UPDATE - POST
        [HttpPost]
        public IActionResult Edit(TodoEditVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var data = HttpContext.Session.GetString("todos");
            if (data == null)
                return RedirectToAction(nameof(Index));

            List<Todo> todos = JsonSerializer.Deserialize<List<Todo>>(data);
            Todo todo = todos.FirstOrDefault(t => t.Id == vm.Id);

            if (todo != null)
            {
                todo.Libelle = vm.Libelle;
                todo.Description = vm.Description;
                todo.State = vm.State;
            }

            HttpContext.Session.SetString("todos", JsonSerializer.Serialize(todos));
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var data = HttpContext.Session.GetString("todos");
            if (data == null)
                return RedirectToAction(nameof(Index));

            List<Todo> todos = JsonSerializer.Deserialize<List<Todo>>(data);
            Todo todo = todos.FirstOrDefault(t => t.Id == id);

            if (todo != null)
                todos.Remove(todo);

            HttpContext.Session.SetString("todos", JsonSerializer.Serialize(todos));
            return RedirectToAction(nameof(Index));
        }
    }
}
