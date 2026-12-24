using System.ServiceModel;
namespace CypherSoapServiceApp
{
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        string cypherencrypt(string enstr, int seed);

        [OperationContract]
        string cypherdecrypt(string destr, int seed);
    }
}