using Chapeau.Enums;
using Chapeau.Models;
using Chapeau.Models.OrdersModels;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Reflection.PortableExecutable;

namespace Chapeau.Repositories.OrdersRepos
{
    public class OrderRepository : IOrderRepository
    {
        private readonly string? _connectionString;

        public OrderRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        List<Order> orders = new();

        Models.OrdersModels.Order ReadOrder(SqlDataReader reader)
        {
            int orderID = (int)reader["OrderID"];
            int tableID = (int)reader["TableID"];
            bool isCompleted = (bool)reader["IsCompleted"];
            DateTime orderedAt = (DateTime)reader["OrderedAt"];
            string? feedback = reader["Feedback"] as string;
            return new Order(orderID, tableID, isCompleted, orderedAt, feedback);
        }

        Models.OrdersModels.OrderItem ReadOrderItem(SqlDataReader reader)
        {
            int orderedItemID = (int)reader["OrderedItemID"];
            int orderID = (int)reader["OrderID"];
            int itemID = (int)reader["ItemID"];
            int quantity = (int)reader["Quantity"];
            var status = ParsePrepStatus(reader["PrepStatus"]);
            DateTime createdAt = (DateTime)reader["CreatedAt"];
            string? note = reader["Note"] == DBNull.Value ? null : (string)reader["Note"];
            var course = ParseCourse(reader["Course"]);
            return new Models.OrdersModels.OrderItem(orderedItemID, orderID, itemID, quantity, status, createdAt, note, course);
        }

        MenuItem ReadMenuItem(SqlDataReader reader)
        {
            string name = (string)reader["Name"];
            Category category = ParseCategory(reader["Category"]);
            Cards card = (Cards)(int)reader["CardID"];
            decimal price = (decimal)reader["Price"];
            decimal vatRate = (decimal)reader["VATRate"];

            return new MenuItem(name, price, vatRate, category, card);
        }

        public Order? GetOrderById(int id, List<Order> orders)
        {
            return orders.FirstOrDefault(o => o.OrderID == id);
        }

        public List<Order> GetOrdersByRole(User user)
        {
            var orders = new List<Order>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(GetCombinedQuery(user), conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        FillOrders(reader, orders);
                    }
                }
            }
            return orders;
        }

        string GetCombinedQuery(User user)
        {
            // Replace the SELECT statement in GetCombinedQuery with the corrected version
            string selectStatement = @"
                SELECT O.OrderID, O.TableID, O.IsCompleted, O.OrderedAt, O.Feedback,
                       OI.OrderedItemID, OI.OrderID, OI.ItemID, OI.Quantity, OI.PrepStatus, OI.CreatedAt, OI.Note, OI.Course,
                       M.[Name], M.Price, M.Category, 
                       MCI.CardID, 
                       AT.VATRate
                FROM ORDERS AS O
                JOIN ORDERED_ITEM AS OI ON O.OrderID = OI.OrderID
                JOIN MENU_ITEM AS M ON OI.ItemID = M.ItemID
                JOIN MENU_CARD_ITEM AS MCI ON M.ItemID = MCI.ItemID
                JOIN ALCOHOL_TAX AS AT ON M.IsAlcoholic = AT.IsAlcoholic
            ";
            //return drink orders for the bartender, else return food
            string returnOrdersForBarOrKitchen = user.Role == Role.Bartender
                ? "WHERE MCI.CardID = 3"
                : "WHERE MCI.CardID IN (1,2)";

            return selectStatement + " " + returnOrdersForBarOrKitchen;
        }

        private void FillOrders(SqlDataReader reader, List<Order> orders)
        {
            OrderItem item = ReadOrderItem(reader);
            Order order = ReadOrder(reader);
            int orderId = order.OrderID;

            //Find existing order
            var existingOrder = GetOrderById(orderId, orders);
            if (existingOrder != null)
            {
                if (!existingOrder.Items.Any(i => i.OrderedItemID == item.OrderedItemID))
                {
                    item.MenuItem = ReadMenuItem(reader);
                    existingOrder.Items.Add(item);
                }
            }
            else //Add new order with its items
            {
                item.MenuItem = ReadMenuItem(reader);
                order.Items.Add(item);
                orders.Add(order);
            }
        }

<<<<<<< Updated upstream
        Category ParseCategory(object? value)
=======
        private Models.OrdersModels.Order ReadOrder(SqlDataReader reader)
        {
            int orderID = (int)reader["OrderID"];
            int tableID = (int)reader["TableID"];
            bool isCompleted = (bool)reader["IsCompleted"];
            DateTime orderedAt = (DateTime)reader["OrderedAt"];
            string? feedback = reader["Feedback"] as string;
            return new Order(orderID, tableID, isCompleted, orderedAt);
        }

        private Models.OrdersModels.OrderItem ReadOrderItem(SqlDataReader reader)
        {
            int orderedItemID = (int)reader["OrderedItemID"];
            int orderID = (int)reader["OrderID"];
            int itemID = (int)reader["ItemID"];
            int quantity = (int)reader["Quantity"];
            var status = ParsePrepStatus(reader["PrepStatus"]);
            DateTime createdAt = (DateTime)reader["CreatedAt"];
            string? note = reader["Note"] == DBNull.Value ? null : (string)reader["Note"];
            var course = ParseCourse(reader["Course"]);
            return new Models.OrdersModels.OrderItem(orderedItemID, orderID, itemID, quantity, status, createdAt, note, course);
        }

        private MenuItem ReadMenuItem(SqlDataReader reader)
        {
            string name = (string)reader["Name"];
            Category category = ParseCategory(reader["Category"]);
            Cards card = (Cards)(int)reader["CardID"];
            decimal price = (decimal)reader["Price"];
            decimal vatRate = (decimal)reader["VATRate"];

            return new MenuItem(name, price, vatRate, category, card);
        }
        private Category ParseCategory(object? value)
>>>>>>> Stashed changes
        {
            Enum.TryParse(value?.ToString(), out Category category);
            return category;
        }

        PrepStatus ParsePrepStatus(object? value)
        {
            Enum.TryParse(value?.ToString(), out PrepStatus status);
            return status;
        }

        Course ParseCourse(object? value)
        {
            if (value is null)
                throw new Exception("Value of course is null");
            Enum.TryParse(value.ToString(), out Course course);
            return course;
        }

        //Hanieh method
        public Order? GetOrderWithDetails(int tableId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT o.OrderID, oi.OrderedItemID, oi.ItemID, oi.Quantity, oi.PrepStatus, oi.CreatedAt, oi.Note, oi.Course, 
                   m.Name, m.Price, m.IsAlcoholic, m.Category, mci.CardID
            FROM ORDERS o
            JOIN ORDERED_ITEM oi ON o.OrderID = oi.OrderID
            JOIN MENU_ITEM m ON oi.ItemID = m.ItemID
            JOIN MENU_CARD_ITEM mci ON m.ItemID = mci.ItemID
            WHERE o.TableID = @TableID AND o.IsCompleted = 0
            ORDER BY o.OrderedAt DESC";

                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@TableID", tableId);

                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();

                var items = new List<OrderItem>();
                int? orderId = null;
                DateTime? orderedAt = null;

                while (reader.Read())
                {
                    orderId ??= reader.GetInt32(0);
                    orderedAt ??= reader.GetDateTime(5); // Use CreatedAt as fallback if OrderedAt not available

                    int isAlcoholic = Convert.ToInt32(reader["IsAlcoholic"]);
                    decimal vatRate = isAlcoholic == 0 ? 0.09m : 0.21m;
                    string name = reader["Name"].ToString();
                    decimal price = reader.GetDecimal(9);
                    Category category = ParseCategory(reader["Category"]);
                    Cards card = (Cards)Convert.ToInt32(reader["CardID"]);

                    var menuItem = new MenuItem(name, price, vatRate, category, card);

                    var orderItem = new OrderItem(
                        orderedItemID: reader.GetInt32(1),
                        orderID: reader.GetInt32(0),
                        itemID: reader.GetInt32(2),
                        quantity: reader.GetInt32(3),
                        status: Enum.Parse<PrepStatus>(reader.GetString(4)),
                        createdAt: reader.GetDateTime(5),
                        note: reader["Note"] as string,
                        course: Enum.TryParse(reader["Course"]?.ToString(), out Course courseVal) ? courseVal : Course.Starters
                    )
                    {
                        MenuItem = menuItem,
                        Price = menuItem.Price // <-- This line ensures the price is set!
                    };

                    items.Add(orderItem);
                }

                if (orderId == null)
                    return null;

                var groupedItems = items
                    .GroupBy(i => i.ItemID)
                    .Select(g =>
                    {
                        var first = g.First();
                        first.Quantity = g.Sum(x => x.Quantity);
                        return first;
                    }).ToList();

                decimal lowVAT = groupedItems
                    .Where(i => i.MenuItem != null && i.MenuItem.VatRate == 0.09m)
                    .Sum(i => i.MenuItem.Price * i.Quantity * (0.09m / 1.09m));
                decimal highVAT = groupedItems
                    .Where(i => i.MenuItem != null && i.MenuItem.VatRate == 0.21m)
                    .Sum(i => i.MenuItem.Price * i.Quantity * (0.21m / 1.21m));

                var order = new Order(orderId.Value, tableId, false, orderedAt ?? DateTime.Now)
                {
                    Items = groupedItems,
                    LowVAT = lowVAT,
                    HighVAT = highVAT
                };

                return order;
            }
        }

    }
}
