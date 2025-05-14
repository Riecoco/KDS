namespace Chapeau.Repositories.Orders
{
    public class OrderedItemRepo : IOrderedItemRepo
    {
        private readonly string? _connectionString;
        public OrderedItemRepo(IConfiguration configuration)
        {
            //get (database) connectionstring from appsettings
            _connectionString = configuration.GetConnectionString("Chapeau");
        }
    }
}
