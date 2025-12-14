using Microsoft.AspNetCore.Mvc;
using todo.Filters;
using todo.Models;
using todo.Services;
using todo.ViewModels;

namespace todo.Controllers
{
    [AuthFilter]
    public class todoController : Controller
    {

        private readonly todoService service;

        public todoController(todoService todoService)
        {
            service = todoService;
        }



        [Route("/add")]
        public IActionResult Add()
        {
            return View();
        }


        [Route("/add")]
        [HttpPost]
        public IActionResult Add(AddTodoVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            service.AddTodo(vm);

            return RedirectToActionPermanent(nameof(List));
        }

        [Route("/")]
        public IActionResult List()
        {
            ViewBag.todos = service.GetAllTodos();
            return View();
        }

        [Route("/edit/{title}")]
        public IActionResult Edit(String title)
        {
            todoEditVm vm = service.GetEditVmByTitle(title);
            return View(vm);
        }

        [HttpPost]
        [Route("/edit/{title}")]
        public IActionResult Edit(todoEditVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            service.EditTodo(vm);

            return RedirectToActionPermanent(nameof(List));
        }

        [Route("/delete/{title}")]
        [HttpPost]
        public IActionResult Delete(string title)
        {
            service.DeleteTodoByTitle(title);
            return RedirectToAction(nameof(List));
        }
    }
}

