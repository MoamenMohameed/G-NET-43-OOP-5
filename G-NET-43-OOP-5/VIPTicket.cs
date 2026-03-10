using G_NET_43_OOP_5.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_3.Cinema
{
    public class VIPTicket : Ticket  
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50;

        public VIPTicket(string movieName, decimal price, bool loungeAccess)
            : base(movieName, price + 50)
        {
            LoungeAccess = loungeAccess;
        }

        public override string ToString()
        {
            return $" | Lounge Access: {LoungeAccess} | Service Fee: {ServiceFee}";
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Lounage Access {LoungeAccess}, Service Fee {ServiceFee}");
        }

        public override object Clone()
        {
            VIPTicket vipticket = (VIPTicket)this.MemberwiseClone();
             
            return vipticket;
        }


    }
}
