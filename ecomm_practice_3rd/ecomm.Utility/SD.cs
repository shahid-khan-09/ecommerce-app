using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm.Utility
{
    public static class SD
    {
        public const string Role_Admin = "Admin_User";
        public const string Role_Employee = "Employee_User";
        public const string Role_Company = "Company_User";
        public const string Role_Individual = "Individual_User";
        //Session
        public const string Ss_CartSessionCount = " Cart Count Session";    //Ss_CartSessionCount= string variable

        //decide product's price according to quantiy
        public static double GetPriceBasedOnQuantity(double quantity, double price, double price50, double price100)
        {
            if (quantity < 50)
                return price;  //if user purchase less than 50
            else if (quantity < 100)
                return price50;  //if user purchase more than 50 and less than 100 
            return price100;  //user purchase 100 or more than 100
        }
        //Order Status
        public const string OrderStatusPending = "Pending";
        public const string OrderStatusApproved = "Approved";
        public const string OrderStatusInProgress = "Processing";
        public const string OrderStatusShipped = "Shipped";
        public const string OrderStatusCancelled = "Cancelled";
        public const string OrderStatusRefunded = "Refunded";

        //Payment Status
        public const string PaymentStatusPending = "Pending";
        public const string PaymentStatusApproved = "Approved";
        public const string PaymentStatusDelayPayment = "DelayStatusPayment";
        public const string PaymentStatusRejected = "Rejected";
    }

}
