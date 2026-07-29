using System;

namespace Online_Book_Shop
{
    internal class Order
    {
        int order_id;
        int book_id;
        int buyer_id;
        DateTime order_date;
        DateTime due_date;
        DateTime return_date;
        decimal penalty_amount;
        string status;

        public Order(bool insertData = true)
        {
            this.setOrder_id(5008);
            this.setBook_id(2002);
            this.setBuyer_id(3003);
            this.setOrder_date(DateTime.Parse("2023-10-01"));
            this.setDue_date(DateTime.Parse("2023-10-10"));
            this.setReturn_date(DateTime.Parse("2023-10-12"));
            this.setPenalty_amount(100.50m);
            this.setStatus("Returned");

            if (insertData)
            {
                getInsertOrder();
            }
        }

        public void setOrder_id(int id) => order_id = id;
        public void setBook_id(int id) => book_id = id;
        public void setBuyer_id(int id) => buyer_id = id;
        public void setOrder_date(DateTime date) => order_date = date;
        public void setDue_date(DateTime date) => due_date = date;
        public void setReturn_date(DateTime date) => return_date = date;
        public void setPenalty_amount(decimal amount) => penalty_amount = amount;
        public void setStatus(string s) => status = s;

        public int getOrder_id() => order_id;
        public int getBook_id() => book_id;
        public int getBuyer_id() => buyer_id;
        public DateTime getOrder_date() => order_date;
        public DateTime getDue_date() => due_date;
        public DateTime getReturn_date() => return_date;
        public decimal getPenalty_amount() => penalty_amount;
        public string getStatus() => status;

        private void getInsertOrder()
        {
            string query = $"INSERT INTO [Order] (Orderid, BookId, BuyerID, Orderdate, Status, Duedate, Returndate, Penaltyamount) " +
                           $"VALUES ({order_id}, {book_id}, {buyer_id}, '{order_date:yyyy-MM-dd}', '{status}', '{due_date:yyyy-MM-dd}', '{return_date:yyyy-MM-dd}', {penalty_amount});";
            Database.insert(query);
        }
    }
}
