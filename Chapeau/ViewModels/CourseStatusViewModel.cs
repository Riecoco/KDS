using Chapeau.Models.OrdersModels;
using Chapeau.Enums;
namespace Chapeau.ViewModels
{
    public class CourseStatusViewModel
    {
        public required Order Order { get; set; }
        public Course Course { get; set; }
    }
}
