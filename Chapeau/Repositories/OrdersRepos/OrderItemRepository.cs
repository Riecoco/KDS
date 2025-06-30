using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories.OrdersRepos
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly string? _connectionString;

        public OrderItemRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        //using a representative OrderItem for these methods
        public void ChangeItemStatus(OrderItem orderItem)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE ORDERED_ITEM SET PrepStatus = @PrepStatus WHERE OrderedItemID = @OrderedItemID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PrepStatus", orderItem.Status.ToString());
                cmd.Parameters.AddWithValue("@OrderedItemID", orderItem.OrderedItemID);
                conn.Open();
                if (cmd.ExecuteNonQuery() != 1)
                {
                    throw new Exception($"Could not change the preparation status for item #{orderItem.OrderedItemID}");
                }
            }
        }

        public void ChangeOrderStatus(OrderItem orderItem, int[] cardIds)
        {
            string query = BuildChangeOrderStatusQuery(cardIds);
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                AddChangeOrderStatusParameters(cmd, orderItem, cardIds);
                conn.Open();
                if (cmd.ExecuteNonQuery() < 1)
                    throw new Exception($"Unsuccessful status change for items belonging to #{orderItem.OrderID}");
            }
        }

        public void ChangeCourseStatus(OrderItem orderItem, int[] cardIds)
        {
            string query = BuildChangeCourseStatusQuery(cardIds);
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                AddChangeCourseStatusParameters(cmd, orderItem, cardIds);
                conn.Open();
                if (cmd.ExecuteNonQuery() < 1)
                    throw new Exception($"Unsuccessful status change for items belonging to #{orderItem.OrderID}");
            }
        }

        private string BuildChangeOrderStatusQuery(int[] cardIds)
        {
            var cardIdParameters = cardIds.Select((id, i) => $"@CardId{i}").ToArray();
            string inClause = string.Join(", ", cardIdParameters);
            return $@"UPDATE OI SET PrepStatus = @PrepStatus 
                      FROM ORDERED_ITEM AS OI 
                      JOIN MENU_CARD_ITEM AS MCI ON OI.ItemID = MCI.ItemID 
                      WHERE OI.OrderID = @OrderID AND MCI.CardID IN ({inClause})";
        }

        private string BuildChangeCourseStatusQuery(int[] cardIds)
        {
            var cardIdParameters = cardIds.Select((id, i) => $"@CardId{i}").ToArray();
            string inClause = string.Join(", ", cardIdParameters);
            return $@"UPDATE OI SET PrepStatus = @PrepStatus 
                      FROM ORDERED_ITEM AS OI 
                      JOIN MENU_CARD_ITEM AS MCI ON OI.ItemID = MCI.ItemID 
                      WHERE OI.OrderID = @OrderID AND OI.Course = @Course AND MCI.CardID IN ({inClause})";
        }

        //so long as it is due to user input (form/checkbox etc) must parameterise input
        private void AddChangeOrderStatusParameters(SqlCommand cmd, OrderItem orderItem, int[] cardIds)
        {
            cmd.Parameters.AddWithValue("@PrepStatus", orderItem.Status.ToString());
            cmd.Parameters.AddWithValue("@OrderID", orderItem.OrderID);
            for (int i = 0; i < cardIds.Length; i++)
                cmd.Parameters.AddWithValue($"@CardId{i}", cardIds[i]);
        }

        private void AddChangeCourseStatusParameters(SqlCommand cmd, OrderItem orderItem, int[] cardIds)
        {
            cmd.Parameters.AddWithValue("@Course", orderItem.Course.ToString());
            cmd.Parameters.AddWithValue("@PrepStatus", orderItem.Status.ToString());
            cmd.Parameters.AddWithValue("@OrderID", orderItem.OrderID);
            for (int i = 0; i < cardIds.Length; i++)
                cmd.Parameters.AddWithValue($"@CardId{i}", cardIds[i]);
        }

        //FERNANDO'S CODE
        string GetFCPSQuery()
        {
            return @"UPDATE O
                     SET O.PrepStatus = @Status
                     FROM ORDERED_ITEM AS O
                     JOIN MENU_ITEM AS M ON O.ItemID = M.ItemID
                     WHERE O.OrderID = @OrderID 
                     AND M.Category = @category";
        }

        public void ChangeFoodCoursePrepStatus(int orderID, Category category, PrepStatus status)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = GetFCPSQuery();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Connection.Open();
                    cmd.Parameters.AddWithValue("@Category", category.ToString());
                    cmd.Parameters.AddWithValue("@OrderID", orderID.ToString());
                    cmd.Parameters.AddWithValue("@Status", status.ToString());
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw new Exception($"Error interrupted handling the request to change food course preparation status: {ex.Message}");
            }
        }
    }
}
