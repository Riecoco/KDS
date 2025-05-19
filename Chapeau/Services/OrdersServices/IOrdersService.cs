using Chapeau.Models.OrdersModels;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrdersService
    {
        List<Orders> GetAll();
        List<Orders> GetRunning();
        List<Orders> GetCompleted();
    }
}
