namespace Chapeau.Models.OrdersModels
{
    public class StaffOrders
    {
        public int StaffID;
        public int OrderID;

        public StaffOrders(int staffID, int orderID)
        {
            StaffID = staffID;
            OrderID = orderID;
        }
    }
}
