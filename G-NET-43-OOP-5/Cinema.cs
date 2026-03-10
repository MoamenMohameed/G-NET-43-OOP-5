using G_NET_42_OOP_3.Cinema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_2.Cineam
{
    internal class Cinema 
    {
        public string CinemaName { get; set; }

        private Projector projector;
        private Ticket[] tickets ;

        public Cinema(string name)
        {
            CinemaName = name;
            projector = new Projector();
            tickets = new Ticket[20];
        }


        public Ticket this[int index]
        {
            get
            {
                if (index >= 0 && index < tickets.Length)
                    return tickets[index];
                else
                    throw new ArgumentOutOfRangeException("Index out of range.");
            }
            set
            {
                if (index >= 0 && index < tickets.Length)
                    tickets[index] = value;
                else
                    throw new ArgumentOutOfRangeException("Index out of range.");
            }
        }

        public Ticket GetMovieByName(string movieName)
        {
            foreach (var t in tickets)
            {
                if (t != null && t.MovieName.Equals(movieName))
                    return t;
            }
             throw new Exception("can't Found");
        }

        public void AddTicket(Ticket ticket)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = ticket;
                    Console.WriteLine($"Ticket for {ticket.MovieName} added at index {i}.");
                    return;
                }
            }
            Console.WriteLine("No available slots for new tickets.");
        }


        public void PrintAllTickets()
        {
            Console.WriteLine("----- Tickets List -----");

            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] != null)
                {
                    //Console.WriteLine(tickets[i].ToString());
                    tickets[i].PrintTicket();
                }
            }
        }

        public void OpenCinema()
        {
            Console.WriteLine($"{CinemaName} is now OPEN");
            projector.Start();
        }

        public void CloseCinema()
        {
            Console.WriteLine($"{CinemaName} is now CLOSED");
            projector.Stop();
        }

        public static void ProcessTicket(Ticket t)
        {
            t.PrintTicket();
        }
    }
}

