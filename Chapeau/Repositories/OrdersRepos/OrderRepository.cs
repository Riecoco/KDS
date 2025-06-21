using Chapeau.Enums;
using Chapeau.Models;
using Chapeau.Models.OrdersModels;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Reflection.PortableExecutable;

namespace Chapeau.Repositories.OrdersRepos
{
    public class OrderRepository: IOrderRepository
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

        Category ParseCategory(object? value)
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

    }
}
