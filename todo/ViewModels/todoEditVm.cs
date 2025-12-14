using System.ComponentModel.DataAnnotations;
using todo.Enums;

namespace todo.ViewModels
{
    public class todoEditVm
    {

        
        public string title { get; set; }

        [MaxLength(200, ErrorMessage = "la description ne doit pas depasser 200 caractere")]
        public string? desc { get; set; }

        public State state { get; set; }


        [DataType(DataType.Date)]
        public DateTime dateLimit { get; set; }
    }
}
