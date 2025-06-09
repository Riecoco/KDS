using Chapeau.Models.OrdersModels;
using Microsoft.Data.SqlClient;
using Chapeau.Repositories;
using Chapeau.Repositories.OrdersRepos;
using Chapeau.ViewModels;

namespace Chapeau.Repositories.OrdersRepos
{
    public class OrdersRepo : IOrdersRepo
    {
        private readonly string? _connectionString;
        private readonly IOrderedItemRepo _orderedItemRepo;

        public OrdersRepo(IConfiguration configuration, IOrderedItemRepo orderedItemRepo)
        {
            //get (database) connectionstring from appsettings
            _connectionString = configuration.GetConnectionString("g3project");
            _orderedItemRepo = orderedItemRepo;
        }

        List<Orders> ordersList = new List<Orders>();

        public Orders? GetOrderById(int id)
        {
            return ordersList.FirstOrDefault(x => x.OrderID == id);
        }

        //creating architecture that supports nesting.
        public Orders ReadOrder(SqlDataReader reader)
        {
            int orderID = (int)reader["OrderID"];
            int tableID = (int)reader["TableID"];
            bool isCompleted = (bool)reader["IsCompleted"];
            DateTime orderedAt = (DateTime)reader["OrderedAt"];
            string? feedback = reader["Feedback"] as string;

            return new Orders(orderID, tableID, isCompleted, orderedAt, feedback);
        }

        //Nana Yaa's Methods
        //orders that have lunch or dinner items should not be shown for the bartender

        private string GetBaseQuery()
        {
            return @"SELECT DISTINCT O.OrderID, O.TableID, O.IsCompleted, O.OrderedAt, O.Feedback 
             FROM ORDERS AS O 
             JOIN ORDERED_ITEM AS OI ON O.OrderID = OI.OrderID
             JOIN MENU_ITEM AS M ON OI.ItemID = M.ItemID
             JOIN MENU_CARD_ITEM AS MCI ON M.ItemID = MCI.ItemID ";
        }

        //modern version of a switch-case block, maps the role to the condition. last line means everything else returns null.
        private string? GetCardFilterForRole(string role)
        {
            return role switch
            {
                "Bartender" => "WHERE MCI.CardID = 3",
                "Chef" => "WHERE MCI.CardID IN(1,2)",
                _ => null
            };
        }

        private string QueryByRoleAndStatus(string role)
        {
            string baseQuery = GetBaseQuery();
            string? cardFilter = GetCardFilterForRole(role);
            string endClause = " AND O.IsCompleted = @IsCompleted ORDER BY OrderedAt DESC";

            if (cardFilter == null) return string.Empty;

            return baseQuery + cardFilter + endClause;
        }

        public List<Orders> GetOrdersByStatusAndRole(bool isCompleted, string role)
        {
            List<Orders> orders = new List<Orders>();
            string query = QueryByRoleAndStatus(role);
            if (string.IsNullOrEmpty(query))
                return orders;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IsCompleted", isCompleted);
                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    orders.Add(ReadOrder(reader));
                }
            }
            return orders;
        }

        public void ChangeOrderStatus(Orders order)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE ORDERS SET IsCompleted = @IsCompleted WHERE OrderID = @OrderID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", order.OrderID);
                cmd.Parameters.AddWithValue("@IsCompleted", order.IsCompleted);
                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Orders> GetAll()
        {
            List<Orders> orders = new List<Orders>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT OrderID, TableID, IsCompleted, OrderedAt, Feedback FROM ORDERS ORDER BY OrderedAt DESC";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Orders order = ReadOrder(reader);
                    orders.Add(order);
                }
            }
            return orders;
        }

        // What is supposed to happen?
        // for each order in the model that is displayed on the screen, 
        // I want to display the ordered items that belong to that order (this means that the orderid in that ordereditem must match the orderid in the order
        // how can i do that?
        // 1. get orders from the database. This means all full orders not just their name and price
        // 2. get a list of ordered items from the database
        // 3. sift through this list to find items that have orderid = orderid of the order? perhaps make a method GetMatchingItems this will not return first or default but rather just checks if it matches the order id
        //    maybe something like
        //    List<OrderedItem> GetMatchingItems(Orders order, List<OrderedItem> items){
        //      List<OrderedItem> matches = new();
        //      matches.Add(x => x.OrderID == order.OrderID);
        //      return matches;
        //    } 
        //    void AddItems(Order order, List<OrderedItem> items) {
        //      order.OrderedItems.AddRange(items);
        //    }
        // 4. display the list of orders with their items in the view
        // alternate solution:
        // create an sql query that groups all the items in the database by orderid, select all the rows with argument orderid and store them in a list
        // ai solution:
        /*
            // 3. Group items by OrderID first
                var itemsByOrder = allItems.GroupBy(i => i.OrderID)  // grooups items by order id
                           .ToDictionary(g => g.Key, g => g.ToList()); // puts the items in a dictionary, the key is the orderid, the value is the list of grouped items

            // 4. Assign items to orders
                foreach (var order in orders)
                {
                    if (itemsByOrder.TryGetValue(order.OrderID, out var items)) //if there is are items that have order.orderid, take those items and assign them to the order's list
                        order.OrderedItems = items;
                }
         */

        //Hanieh Method
        public OrderSummary GetOrderSummary(int tableId)
        {
            var items = new List<OrderItemSummary>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT 
                o.OrderID,
                mi.Name,
                oi.Quantity,
                mi.Price,
                COALESCE(at.VATRate, 0.00) AS VATRate
            FROM ORDERS o
            JOIN ORDERED_ITEM oi ON o.OrderID = oi.OrderID
            JOIN MENU_ITEM mi ON oi.ItemID = mi.ItemID
            LEFT JOIN ALCOHOL_TAX at ON mi.IsAlcoholic = at.IsAlcoholic
            WHERE o.OrderID = (
                SELECT TOP 1 OrderID
                FROM ORDERS
                WHERE TableID = @TableID AND IsCompleted = 0
                ORDER BY OrderedAt DESC
            );";

                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@TableID", tableId);

                connection.Open();
                int? orderId = null; // <--- new variable to capture the OrderID

                using SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    if (orderId == null)
                        orderId = reader.GetInt32(0); // <--- get OrderID from first column

                    items.Add(new OrderItemSummary
                    {
                        ItemName = reader.GetString(1),       // shifted by 1
                        Quantity = reader.GetInt32(2),
                        UnitPrice = reader.GetDecimal(3),
                        VATRate = reader.GetDecimal(4)
                    });
                }


                    return new OrderSummary
                    {
                        TableID = tableId,
                        OrderID = orderId ?? 0,
                        Items = items
                    };
                }
            }


        //Micaela's methods
        public Orders? GetByID(int tableId)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = "SELECT * FROM [Orders] WHERE TableID = @TableID AND IsCompleted = 0";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@TableID", tableId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadOrder(reader);
                    }
                }
            }

            return null;
        }

        public void Add(Orders order)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = @"INSERT INTO [Order] (TableID, Feedback, OrderedAt, IsCompleted)
                                 VALUES (@TableID, @Feedback, @OrderedAt, @IsCompleted)";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@TableID", order.TableID);
                cmd.Parameters.AddWithValue("@Feedback", order.Feedback ?? "");
                cmd.Parameters.AddWithValue("@OrderedAt", order.OrderedAt);
                //cmd.Parameters.AddWithValue("@IsCompleted", order.OrderSatus.ToString());
                cmd.Parameters.AddWithValue("@IsCompleted", order.IsCompleted);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Orders order)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = @"UPDATE [Order] 
                                 SET TableID = @TableID, Feedback = @Feedback, OrderedAt = @OrderedAt, IsCompleted = @status 
                                 WHERE OrderID = @OrderID";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@TableID", order.TableID);
                cmd.Parameters.AddWithValue("@Feedback", order.Feedback ?? "");
                cmd.Parameters.AddWithValue("@OrderedAt", order.OrderedAt);
                //cmd.Parameters.AddWithValue("@IsCompleted", order.OrderSatus.ToString());
                cmd.Parameters.AddWithValue("@IsCompleted", order.IsCompleted);
                cmd.Parameters.AddWithValue("@OrderID", order.OrderID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(Orders order)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = "DELETE FROM [Order] WHERE OrderID = @orderID";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@orderID", order.OrderID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        //Fernando's method testing drink and food statuses
        public TableOrderStatus GetTableOrderStatus(int tableId)
        {
            var status = new TableOrderStatus();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                // First check if order exists
                string orderCheck = @"
            SELECT TOP 1 OrderID 
            FROM ORDERS 
            WHERE TableID = @TableID AND IsCompleted = 0 
            ORDER BY OrderedAt DESC";

                SqlCommand checkCmd = new SqlCommand(orderCheck, connection);
                checkCmd.Parameters.AddWithValue("@TableID", tableId);

                connection.Open();
                var orderId = checkCmd.ExecuteScalar();

                if (orderId != null)
                {
                    // Existing query but add a null check for items
                    string query = @"
                SELECT 
                    oi.PrepStatus,
                    CASE 
                        WHEN mci.CardID = 3 THEN 'Drink'
                        ELSE 'Food'
                    END as ItemType
                FROM ORDERED_ITEM oi 
                JOIN MENU_ITEM mi ON oi.ItemID = mi.ItemID
                JOIN MENU_CARD_ITEM mci ON mi.ItemID = mci.ItemID
                WHERE oi.OrderID = @OrderID";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@OrderID", orderId);

                    using SqlDataReader reader = command.ExecuteReader();
                    // Rest of your existing code for reading statuses
                    while (reader.Read())
                    {
                        var prepStatus = Enum.Parse<PrepStatus>(reader["PrepStatus"].ToString());
                        var itemType = reader["ItemType"].ToString();

                        if (itemType == "Drink")
                        {
                            status.HasDrinks = true;
                            if (status.DrinkStatus == null || prepStatus > status.DrinkStatus)
                                status.DrinkStatus = prepStatus;
                        }
                        else
                        {
                            status.HasFood = true;
                            if (status.FoodStatus == null || prepStatus > status.FoodStatus)
                                status.FoodStatus = prepStatus;
                        }
                    }
                }
            }

            return status;
        }
    }
}

