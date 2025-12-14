using todo.Models;
using todo.ViewModels;

namespace todo.Mappers
{
    public class todoMapper
    {
        public Todo toModel(AddTodoVm vm)
        {
            Todo todo = new Todo
            {
              
                Title = vm.title,
                Desc = vm.desc,
                DateLimit = vm.dateLimit,
                State = Enums.State.Todo
            };
            return todo;
        }

        public todoEditVm toEditVm(Todo todo)
        {
            todoEditVm vm = new todoEditVm
            {
                title = todo.Title,
                dateLimit = todo.DateLimit,
                desc = todo.Desc,
                state = todo.State
            };
            return vm;

        }
    }
}
