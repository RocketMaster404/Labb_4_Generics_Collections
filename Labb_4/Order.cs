namespace Labb_4
{
   internal class Order
   {
      // I denna klass använder vi i stället private fields
      static int orderIdCounter = 1;
      private int _orderId;
      private List<MenuItem> _orderItems;
      private int _tableNumber;

      public int OrderId
      {
         get { return _orderId; }
         set { _orderId = value; }

      }

      public Order(List<MenuItem> orderItems, int tableNumber)
      {
         // Automatiskt skapande av id
         _orderId = orderIdCounter;
         orderIdCounter++;
         _orderItems = orderItems;
         _tableNumber = tableNumber;
      }

      public void ShowOrder()
      {
         decimal sum = 0;
         Console.WriteLine($"Order: {_orderId}");

         foreach(var order in _orderItems)
         {
            sum += order.Price;
            Console.WriteLine($"1 st {order.Name}");
         }
         Console.WriteLine($"Summa {sum} Kr");
         Console.WriteLine($"Till bord nummer {_tableNumber}");
         Console.WriteLine();
      }
   }
}
