using System;
using System.ServiceModel;
using System.ServiceModel.Description;

namespace CypherSelfHostServiceProper
{
    [ServiceContract]
    public interface ICypherService
    {
        [OperationContract]
        string cypherencrypt(string enstr, int seed);

        [OperationContract]
        string cypherdecrypt(string destr, int seed);
    }

    public class CypherService : ICypherService
    {
        private int NormalizeSeed(int seed)
        {
            if (seed < 2)
            {
                return 2;
            }

            if (seed > 5)
            {
                return 5;
            }

            return seed;
        }

        public string cypherencrypt(string enstr, int seed)
        {
            if (enstr == null)
            {
                return "";
            }

            seed = NormalizeSeed(seed);
            char[] result = new char[enstr.Length];

            for (int i = 0; i < enstr.Length; i++)
            {
                int eo = (i % 2 == 0) ? 2 : 3;
                int x = seed + eo;
                result[i] = (char)(enstr[i] + x);
            }

            return new string(result);
        }

        public string cypherdecrypt(string destr, int seed)
        {
            if (destr == null)
            {
                return "";
            }

            seed = NormalizeSeed(seed);
            char[] result = new char[destr.Length];

            for (int i = 0; i < destr.Length; i++)
            {
                int eo = (i % 2 == 0) ? 2 : 3;
                int x = seed + eo;
                result[i] = (char)(destr[i] - x);
            }

            return new string(result);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Uri baseAddress = new Uri("http://localhost:8001/CypherService");

            ServiceHost selfHost = new ServiceHost(typeof(CypherService), baseAddress);

            try
            {
                selfHost.AddServiceEndpoint(
                    typeof(ICypherService),
                    new WSHttpBinding(),
                    "Service");

                ServiceMetadataBehavior smb = new ServiceMetadataBehavior();
                smb.HttpGetEnabled = true;
                selfHost.Description.Behaviors.Add(smb);

                selfHost.Open();

                Console.WriteLine("Cypher self-hosting service is running.");
                Console.WriteLine("Service address: http://localhost:8001/CypherService/Service");
                Console.WriteLine("WSDL address: http://localhost:8001/CypherService?wsdl");
                Console.WriteLine();
                Console.WriteLine("Press ENTER to stop the service.");
                Console.ReadLine();

                selfHost.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Service error: " + ex.Message);
                selfHost.Abort();
                Console.WriteLine("Press ENTER to exit.");
                Console.ReadLine();
            }
        }
    }
}