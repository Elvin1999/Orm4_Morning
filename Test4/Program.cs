using Test4.DataAccess;
using Test4.Domain.Abstraction;
using Test4.Domain.Entities;

namespace Test4
{
    public  class Program
    {
        static IUnitOfWork context = new EfUnitOfWork();
        static void Main(string[] args)
        {
            //var c1 = new Customer
            //{
            //    City = "Baku",
            //    CompanyName = "Step IT Academy",
            //    ContactName = "+9942111111"
            //};

            //var c2 = new Customer
            //{
            //    City = "Gence",
            //    CompanyName = "Elvin Academy",
            //    ContactName = "+994-111-11-11"
            //};

            //context.CustomerRepository.AddData(c1);
            //context.CustomerRepository.AddData(c2);

            //context.CustomerRepository.SaveChanges();

            var customers = context.CustomerRepository.GetAll();

            foreach (var c in customers)
            {
                Console.WriteLine($"{c.City} {c.CompanyName} {c.ContactName}");
            }
        }
    }
}
