using System.ServiceModel;
using System.ServiceModel.Web;

namespace CypherRestService
{
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        [WebGet(
            UriTemplate = "enc?text={text}&seed={seed}",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare)]
        string EncryptMessage(string text, string seed);

        [OperationContract]
        [WebGet(
            UriTemplate = "dec?text={text}&seed={seed}",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare)]
        string DecryptMessage(string text, string seed);
    }
}
