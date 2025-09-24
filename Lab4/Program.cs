namespace Lab4
{
    internal class Program
    {
        delegate int Comparisondelegate(Person p1, Person p2);
        static void Main(string[] args)
        {
         List<Person> people = new List<Person>()
            {
                new Person("Alice", 30),
                new Person("Bob", 25),
                new Person("Charlie", 35)
            };
            Comparisondelegate compareByname = (p1, p2) => p1.Name.CompareTo(p2.Name);
            Comparisondelegate compareByage = (p1, p2) => p1.Age.CompareTo(p2.Age);
            Console.WriteLine("Sorting by Name:");
            SortAndDisplay(people, compareByname);
            Console.WriteLine("\nSorting by Age:");
            SortAndDisplay(people, compareByage);
        }
        static void SortAndDisplay(List<Person> people, Comparisondelegate comparison)
        {
            var sortedPeople = people.OrderBy(p => p, Comparer<Person>.Create((p1, p2) => comparison(p1, p2)));
            foreach (var person in sortedPeople)
            {
                Console.WriteLine($"{person.Name}, {person.Age}");
            }
        }
    }
}
