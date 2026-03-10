using G_NET_43_OOP_5.Interfaces;
using System;

public class Ticket : Iprintable, IBookable, ICloneable
{
    private string movieName;
    private Seat seat;
    private TicketType ticketType;
    private decimal price;
    private static int ticketCounter = 0;
    public bool IsBooked { get; private set; }
    public int TicketId { get; }

    public static int GetTotalTicketsSold()
    {
        return ticketCounter;
    }

    public string MovieName
    {
        get { return movieName; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                movieName = value;
        }
    }

    public Seat Seat
    {
        get { return seat; }
        set { seat = value; }
    }

    public TicketType Type
    {
        get { return ticketType; }
        set { ticketType = value; }
    }

    public decimal Price
    {
        get { return price; }
        set
        {
            if (value > 0)
                price = value;
        }
    }

    public decimal PriceAfterTax
    {
        get { return price * 1.14m; }
    }

    public Ticket(string movieName, Seat seat, TicketType ticketType, decimal price)
    {
        MovieName = movieName;
        Seat = seat;
        Type = ticketType;
        Price = price;

        ticketCounter++;
        TicketId = ticketCounter;
    }

    public Ticket(string movieName)
        : this(movieName, new Seat('A', 1), TicketType.Standard, 20)
    {
    }

    public Ticket(string moviename, decimal price)
        
    {
        movieName = moviename;
        Price = price;
        ticketCounter++;           
        TicketId = ticketCounter;
    }


    public decimal CalcTotal(decimal tax)
    {
        decimal total = price * (tax / 100);
        return total + price;
    }

    public void Disccount(ref int discount)
    {
        if (discount > 0 && discount <= price)
        {
            Console.WriteLine("------------- After Discount -------------");
            Console.WriteLine($"Discount Before : {price}");
            Console.WriteLine($"Discount After  :  {price -= discount}");
            Console.WriteLine($"Movie           : {movieName}");
            Console.WriteLine($"Seat            : {seat.row}{seat.number}");
            Console.WriteLine($"Type            : {ticketType}");
            Console.WriteLine($"Price           : {price}");
            Console.WriteLine($"Total (14% tax) : {CalcTotal(0.15m)}");
        }
        else
        {
            Print();
        }
    }

    public void Print()
    {
        Console.WriteLine("------------- Ticket Info -------------");
        Console.WriteLine($"Ticket ID    : {TicketId}");
        Console.WriteLine($"Movie        : {movieName}");
        Console.WriteLine($"Seat         : {seat.row}{seat.number}");
        Console.WriteLine($"Type         : {ticketType}");
        Console.WriteLine($"Price        : {price}");
        Console.WriteLine($"After Tax    : {PriceAfterTax}");
    }

    public override string ToString()
    {
        return $"ID: {TicketId}, Movie: {MovieName}, Price: {Price}, After Tax: {PriceAfterTax}";
    }

    //public virtual void PrintTicket()
    //{
    //    Console.WriteLine($"Ticket ID: {ticketCounter} , Movie Name: {MovieName}, Price: {Price}, PriceAfterTax: {total}");
    //}

    public virtual void PrintTicket()
    {
        Console.WriteLine($"Ticket ID: {TicketId} , Movie Name: {MovieName}, Price: {Price}, PriceAfterTax: {PriceAfterTax}, Booked {(IsBooked? "Yes" : "No")}");
    }

    // Version 1: sets price directly
    public void SetPrice(decimal price)
    {
        Price = price;
    }

    // Version 2: sets price = base × multiplier
    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        Price = basePrice * multiplier;
    }

    public void Book()
    {
        if(IsBooked) 
           Console.WriteLine("Already booked!");
        else
           IsBooked = true;
    }

    public void Cancel()
    {
        if (!IsBooked)
            Console.WriteLine("Not Bokked Yet");
        else 
            IsBooked = false;
    }

   public virtual object Clone()
   {
        Ticket ticket = (Ticket)this.MemberwiseClone();
        ticket.Seat = (Seat)this.Seat.Clone(); 
        return ticket;
   }

}