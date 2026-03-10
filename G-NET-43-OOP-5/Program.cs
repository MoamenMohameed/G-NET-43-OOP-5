using G_NET_42_OOP_2.Cineam;
using G_NET_42_OOP_3.Cinema;
using G_NET_43_OOP_5.Interfaces;

namespace Task
{
    class Program()
    {
        static void Main()
        {
            #region Part 01 : Theoretical Questions
                #region Q1
                /*
                     Q1 : What is an interface in C#? 
                     Why do we use interfaces instead of depending on concrete classes directly?
                     Mention at least three benefits of using interfaces.

                     -- An interface defines a contract that a class must follow. It specifies what a class can do, not how it does it.
                     -- 1/ You need multiple inheritance of behavior
                     -- 2/ You want loose coupling & testability
                     -- 3/ You define capability, not identity

                     -- 1/ Enable polymorphism without inheritance
                    --  2/ Remove tight coupling between classes
                    --  3/ Enable multiple inheritance (behavior)
                 */
                #endregion


                #region Q2
                /*
                    a) What is the problem with this design? Both interfaces have a method called Greet() — how does the class handle it currently?
                    b) How would you fix this so IEnglishSpeaker.Greet() says "Hello" and IArabicSpeaker.Greet() says "Ahlan"? What is this technique called?
                    c) After applying your fix, can you call Greet() directly on a Translator object (e.g. translator.Greet())? Why or why not? How do you call each version?

                    a - proplem in desgin cuz i have functions with same name and class dont understand what should to call so it will call his function 
                    b - to solve this problem use ( Explicit Interface Implementation )
                    c - 

                 */
                Translator test = new Translator();
                        ((IEnglishSpeaker)test).Greet(); // Output : Hello / Ahlan


            #endregion


                #region Q3
                /*
                Explain the difference between a shallow copy and a deep copy.When would you use each one?
                What is the risk of using a shallow copy when the object has reference - type fields ?

                -- shallow copy : A shallow copy copies the object but copies references for reference-type fields.
                                  Value types → copied independently
                                  Reference types → shared (same inner object)
                                  New outer object is created, but inner references point to the same objects
                                  Two objects, same inner references ,Changing inner object affects both copies

                -- Deep Copy : A deep copy copies the object and all nested objects, creating fully independent duplicates.
                               Value types → copied independently (same as shallow)
                               Reference types → new objects created (not shared)
                               Must be implemented manually — clone each nested reference type
                               Two completely independent objects , Changing one never affects the other
                */

                #endregion
                
                #region Q4
                /*
                    var e1 = new Employee { Title = "Dev", Dept = new Department { Name = "IT" } };
                    var e2 = e1.ShallowCopy();
                    e2.Title = "QA";
                    e2.Dept.Name = "Testing";

                    Console.WriteLine($"{e1.Title} - {e1.Dept.Name}"); // Dev - Testing 
                    Console.WriteLine($"{e2.Title} - {e2.Dept.Name}");//  QA - Testing                                                    // Title is stirng so when change make a new string but Dept is object so e1,e2 refer to same referance 
                */
                #endregion


            Cinema cinema = new Cinema("Galaxy");
            cinema.OpenCinema();
            Console.WriteLine("=== Cinema Opened ===");

           
            StandardTicket t1 = new StandardTicket("Inception", 80m, "A5");
            VIPTicket t2 = new VIPTicket("Avengers", 200m, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 130m, true);

            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            
            Console.WriteLine("--- All Tickets ---");
            cinema.PrintAllTickets();

            
            Console.WriteLine("--- Clone Test ---");
            VIPTicket clone = (VIPTicket)t2.Clone();
            clone.MovieName = "Interstellar";

            Console.Write("Original : ");
            t2.PrintTicket();

            Console.Write("Clone    : ");
            clone.PrintTicket();

            
            Console.WriteLine("--- After Cancellation ---");
            t1.Cancel();
            t1.PrintTicket();

           
            Console.WriteLine("--- BookingHelper.PrintAll ---");
            Iprintable[] printables = { t1, t2, t3 };
            BookingHelper.PrintAll(printables);

            
            cinema.CloseCinema();
            Console.WriteLine("=== Cinema Closed ===");
            #endregion
        }
    }

    interface IEnglishSpeaker
    {
        void Greet();
    }

    interface IArabicSpeaker
    {
        void Greet();
    }

    class Translator : IEnglishSpeaker, IArabicSpeaker
    {
        void IArabicSpeaker.Greet()
        {
            Console.WriteLine("Ahlan");
        }
        void IEnglishSpeaker.Greet()
        {
            Console.WriteLine("Hello");
        }
        //public void Greet()
        //{
        //    Console.WriteLine("Hello / Ahlan");
        //}
    }

    class Department { public string Name; }
    class Employee
    {
        public string Title;
        public Department Dept;
        public Employee ShallowCopy() => (Employee)this.MemberwiseClone();
}


}