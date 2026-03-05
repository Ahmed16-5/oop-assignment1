using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_assignment1
{
    public class Ticket
    {
        public string MovieName;
        public TicketType Type;
        public Seat Seat;

        private double Price;

        public Ticket(string movieName, TicketType type, Seat seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public Ticket(string movieName)
            : this(movieName, TicketType.Standard, new Seat('A', 1), 50)
        {
        }

        // a) Calculate total after tax
        public double CalcTotal(double taxPercent)
        {
            var total = Price + (Price * taxPercent / 100);
            return total;
        }

        // b) Apply discount
        // use ref to modify the discount amount passed by the caller
        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0; 
            }
        }

        // c) Print ticket
        public void PrintTicket(double taxPercent)
        {
            Console.WriteLine("===== Ticket Info =====");
            Console.WriteLine($"Movie    : {MovieName}");
            Console.WriteLine($"Type     : {Type}");
            Console.WriteLine($"Seat     : {Seat}");
            Console.WriteLine($"Price    : {Price:F2}");

            double total = CalcTotal(taxPercent);

            Console.WriteLine($"Total ({taxPercent}% tax) : {total:F2}");
        }
    }
}
