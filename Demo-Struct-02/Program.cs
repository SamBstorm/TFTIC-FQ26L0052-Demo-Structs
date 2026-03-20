namespace Demo_Struct_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PostalAddress address;
            address.city = "Gosselies";
            address.street = "Avenue Jean Mermoz";
            address.number = 18;
            address.zipCode = 6041;

            // Création d'une instance avec les valeurs par défauts;
            PostalAddress address2 = new PostalAddress();
            address2.city = "Liège";

            PostalAddress address3 = new PostalAddress()
            {
                city = "Bruxelles",
                zipCode = 1000,
                street = "Avenue des cerisiers"
            };

            address3.city = "Anvers";
            address3.zipCode = 2000;


            PostalAddress address4 = address;
            address4.number++;
            Console.WriteLine($"{address.street} {address.number}\n{address.zipCode} {address.city}");
            Console.WriteLine($"{address4.street} {address4.number}\n{address4.zipCode} {address4.city}");
        }
    }
}
