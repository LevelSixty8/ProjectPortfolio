using MsgApp.Models;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace MsgApp.Controllers
{
    public class MessageController : Controller
    {
        private const string ServiceBaseUrl =
            "http://localhost:11400/Service1.svc/";

        public ActionResult Sender()
        {
            return View(new SenderMessageViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Sender(
            SenderMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await SendMessageAsync(
                    model.SenderID,
                    model.ReceiverID,
                    model.MessageText);

                model.StatusMessage =
                    "Message sent successfully.";

                model.MessageText = "";
            }
            catch (Exception ex)
            {
                model.ErrorMessage =
                    "Error sending message: " + ex.Message;
            }

            return View(model);
        }

        public ActionResult Receiver()
        {
            return View(new ReceiverMessageViewModel
            {
                Messages = new string[0]
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Receiver(
            ReceiverMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Messages = new string[0];
                return View(model);
            }

            try
            {
                model.Messages = await ReceiveMessagesAsync(
                    model.ReceiverID,
                    model.Purge);

                if (model.Messages.Length == 0)
                {
                    model.StatusMessage =
                        "No new messages were found.";
                }
                else if (model.Purge)
                {
                    model.StatusMessage =
                        "New messages retrieved. All stored messages "
                        + "for this receiver were deleted.";
                }
                else
                {
                    model.StatusMessage =
                        "New messages retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                model.Messages = new string[0];

                model.ErrorMessage =
                    "Error receiving messages: " + ex.Message;
            }

            return View(model);
        }

        private static async Task SendMessageAsync(
            string senderID,
            string receiverID,
            string messageText)
        {
            string url =
                ServiceBaseUrl
                + "send?senderID="
                + HttpUtility.UrlEncode(senderID)
                + "&receiverID="
                + HttpUtility.UrlEncode(receiverID)
                + "&msg="
                + HttpUtility.UrlEncode(messageText);

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response =
                    await client.GetAsync(url);

                response.EnsureSuccessStatusCode();
            }
        }

        private static async Task<string[]> ReceiveMessagesAsync(
            string receiverID,
            bool purge)
        {
            string url =
                ServiceBaseUrl
                + "receive?receiverID="
                + HttpUtility.UrlEncode(receiverID)
                + "&purge="
                + purge.ToString().ToLowerInvariant();

            using (HttpClient client = new HttpClient())
            {
                string jsonResult =
                    await client.GetStringAsync(url);

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                string[] messages =
                    serializer.Deserialize<string[]>(jsonResult);

                return messages ?? new string[0];
            }
        }
    }
}