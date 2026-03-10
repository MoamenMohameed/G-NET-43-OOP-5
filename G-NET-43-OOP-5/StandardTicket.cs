using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_3.Cinema
{
    public class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, decimal price, string seatNumber)
            : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override string ToString()
        {
            return  $" | Seat: {SeatNumber}";
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Seat Number {SeatNumber}");
        }
        
        }
}
