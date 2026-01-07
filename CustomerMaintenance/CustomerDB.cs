namespace CustomerMaintenance
{
    public static class CustomerDB
    {
        private const string Dir = @"C:\C#\ExStarts\Files\";
        private const string Path = Dir + "Customers - Copy.dat";
        private const string Sep = " ";

        public static void SaveCustomers(List<Customer> customers)
        {
           using BinaryWriter binaryOut = new(new FileStream(Path, FileMode.Create, FileAccess.Write));

            foreach (Customer customer in customers)
            {
                binaryOut.Write(customer.FirstName + Sep);
                binaryOut.Write(customer.LastName + Sep);
                binaryOut.Write(customer.Email);
            }
        }

        public static List<Customer> GetCustomers()
        {
            if (!Directory.Exists(Dir))
                Directory.CreateDirectory(Dir);

            using BinaryReader binaryIn = new(new FileStream(Path, FileMode.OpenOrCreate, FileAccess.Read));

            List<Customer> customers = new();

            while (binaryIn.PeekChar() != -1)
            {
                    Customer customer = new()
                    {
                        FirstName = binaryIn.ReadString(),
                        LastName = binaryIn.ReadString(),
                        Email = binaryIn.ReadString()
                    };
                    customers.Add(customer);
              
            }
            return customers;
        }
    }
}
