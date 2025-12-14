using System.Text.Json;
using todo.Models;
using todo.ViewModels;
using todo.Mappers;

namespace todo.Services
{
    public class todoService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly todoMapper mapper;

        public todoService(IHttpContextAccessor httpContextAccessor, todoMapper mapper)
        {
            _httpContextAccessor = httpContextAccessor;
            this.mapper = mapper ?? new todoMapper();
        }

        private HttpContext HttpContext => _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HttpContext n'est pas disponible");


        public void AddTodo(AddTodoVm todoVm)
        {
            List<Todo> todos = GetAllTodos();
            todos.Add(mapper.toModel(todoVm));

            String todosJson = JsonSerializer.Serialize(todos);
            HttpContext.Session.SetString("Todos", todosJson);
        }

        public List<Todo> GetAllTodos()
        {
            String todosJson = HttpContext.Session.GetString("Todos");
            if (todosJson == null)
            {
                return new List<Todo>();
            }
            List<Todo> todos = JsonSerializer.Deserialize<List<Todo>>(todosJson) ?? new List<Todo>();
            return todos;
        }

        public Todo GetByTitle(String title)
        {
            List<Todo> todos = GetAllTodos();
            foreach (Todo todo in todos)
            {
                if (todo.Title == title)
                    return todo;
            }
            return null;
        }

        public todoEditVm GetEditVmByTitle(String title)
        {
            Todo todo = GetByTitle(title);
            todoEditVm vm = mapper.toEditVm(todo);
            return vm;
        }

        public void EditTodo(todoEditVm vm)
        {
            List<Todo> todos = GetAllTodos();
            foreach (Todo todo in todos)
            {
                if (todo.Title == vm.title)
                {
                    todo.Desc = vm.desc;
                    todo.DateLimit = vm.dateLimit;
                    todo.State = vm.state;
                }

                
            }
            String todosJson = JsonSerializer.Serialize(todos);
            HttpContext.Session.SetString("Todos", todosJson);

        }

        public void DeleteTodoByTitle(String title)
        {
            Todo todo = GetByTitle(title);
            List<Todo> todos = GetAllTodos();
            if (todos.RemoveAll(t => t.Title == title) > 0)
            {
                String todosJson = JsonSerializer.Serialize(todos);
                HttpContext.Session.SetString("Todos", todosJson);
            }
            
        }
    }
}

