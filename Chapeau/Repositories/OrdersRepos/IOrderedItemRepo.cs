using Chapeau.Models.OrdersModels;
namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrderedItemRepo
    {
        List<OrderedItem> GetAll();

    }
}
