using System.ServiceModel;
using System.ServiceModel.Web;

namespace MessagingRestService
{
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        [WebGet(
            UriTemplate = "send?senderID={senderID}&receiverID={receiverID}&msg={msg}",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare)]
        void SendMsg(string senderID, string receiverID, string msg);

        [OperationContract]
        [WebGet(
            UriTemplate = "receive?receiverID={receiverID}&purge={purge}",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare)]
        string[] ReceiveMsg(string receiverID, bool purge);

        [OperationContract]
        [WebGet(
            UriTemplate = "ping",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare)]
        string Ping();
    }
}