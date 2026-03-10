using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_3.Cinema
{
    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D)
            : base(movieName, is3D ? price + 30 : price)
        {
            Is3D = is3D;
        }

        public override string ToString()
        {
            return base.ToString() + $" | 3D: {Is3D}";
        }
        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Is3D {Is3D}");
        }
    }
}
