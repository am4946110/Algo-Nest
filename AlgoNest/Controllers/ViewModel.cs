using System.ComponentModel.DataAnnotations;
using AlgoNest.Models;

namespace AlgoNest.Controllers
{
    public class ViewModel : MyUser
    {
        [Key]
        public new int Id { get; set; }
        public string Name { get; set; }
    }

}