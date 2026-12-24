using System;
using System.ServiceModel;

namespace CypherConsoleClient
{
    [ServiceContract]
    public interface ICypherService
    {
        [OperationContract]
        string cypherencrypt(string enstr, int seed);

        [OperationContract]
        string cypherdecrypt(string destr, int seed);
    }

    class Program
    {
        static void Main(string[] args)
        {
            WSHttpBinding binding = new WSHttpBinding();

            EndpointAddress address = new EndpointAddress(
                "http://localhost:8001/CypherService/Service"
            );

            ChannelFactory<ICypherService> factory =
                new ChannelFactory<ICypherService>(binding, address);

            ICypherService proxy = factory.CreateChannel();

            Console.WriteLine("Cypher Console Client");
            Console.WriteLine("---------------------");

            Console.Write("Enter message: ");
            string message = Console.ReadLine();

            Console.Write("Enter seed between 2 and 5: ");
            int seed;

            if (!int.TryParse(Console.ReadLine(), out seed))
            {
                Console.WriteLine("Invalid seed. Using seed 2.");
                seed = 2;
            }

            string encrypted = proxy.cypherencrypt(message, seed);
            string decrypted = proxy.cypherdecrypt(encrypted, seed);

            Console.WriteLine();
            Console.WriteLine("Original Message:  " + message);
            Console.WriteLine("Encrypted Message: " + encrypted);
            Console.WriteLine("Decrypted Message: " + decrypted);

            ((IClientChannel)proxy).Close();
            factory.Close();

            Console.WriteLine();
            Console.WriteLine("Press ENTER to exit.");
            Console.ReadLine();
        }
    }
}