namespace PersonalDetails
{
    class Program
    {
        public static void Main(string[] args)
        {
            // Task A — personal details
            string name = "saerthak";
            string address = "Your Address";
            string contactNumber = "+977 9876543210";
            string email = "ghsarthak@gmail.com";
            string college = "Your College Name";
            string course = "Computing";
            int yearOfStudy = 1;
            int age = 20;

            Console.WriteLine("========== Personal Details ==========");
            Console.WriteLine($"Name          : {name}");
            Console.WriteLine($"Address       : {address}");
            Console.WriteLine($"Contact Number: {contactNumber}");
            Console.WriteLine($"Email         : {email}");
            Console.WriteLine($"College       : {college}");
            Console.WriteLine($"Course        : {course}");
            Console.WriteLine($"Year of Study : {yearOfStudy}");
            Console.WriteLine($"Age           : {age}");

            // Task B — quote stored in a field, printed by its own class
            MotivationalQuote quote = new MotivationalQuote("Believe in yourself and keep going.");
            quote.PrintQuote();
        }
    }
}
