using ContactManagerApp.Models;

namespace ContactManagerApp.Data
{
    public class DataSample
    {
        public static void Initialize(AppDbContext context)
        {
            if (context.People.Any()) return;

            var people = new Person[]
            {
                new Person { Name = "Roman", DateOfBirth = new DateTime(1985,3,21), Married = true, Phone = "0988763214", Salary = 15000.50m },
                new Person { Name = "Ivan", DateOfBirth = new DateTime(1992,7,11), Married = false, Phone = "0671541285", Salary = 20000m }
            };

            context.People.AddRange(people);
            context.SaveChanges();
        }
    }
}
