using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Hosting;
using System.Xml.Linq;
using System.ServiceModel.Web;

namespace MessagingRestService
{
    public class Service1 : IService1
    {
        private static readonly object FileLock = new object();
        private static void DisableResponseCaching()
        {
            if (WebOperationContext.Current != null)
            {
                WebOperationContext.Current.OutgoingResponse.Headers[
                    "Cache-Control"] = "no-cache, no-store, must-revalidate";

                WebOperationContext.Current.OutgoingResponse.Headers[
                    "Pragma"] = "no-cache";

                WebOperationContext.Current.OutgoingResponse.Headers[
                    "Expires"] = "0";
            }
        }
        public void SendMsg(string senderID, string receiverID, string msg)
        {
            DisableResponseCaching();

            if (string.IsNullOrWhiteSpace(senderID))
            {
                throw new ArgumentException("Sender ID is required.");
            }

            if (string.IsNullOrWhiteSpace(receiverID))
            {
                throw new ArgumentException("Receiver ID is required.");
            }

            if (string.IsNullOrWhiteSpace(msg))
            {
                throw new ArgumentException("Message text is required.");
            }

            lock (FileLock)
            {
                XDocument document = LoadMessageDocument();

                XElement messageElement = new XElement(
                    "Message",
                    new XElement("MessageID", Guid.NewGuid().ToString()),
                    new XElement("SenderID", senderID.Trim()),
                    new XElement("ReceiverID", receiverID.Trim()),
                    new XElement("Timestamp", DateTime.UtcNow.ToString("o")),
                    new XElement("Text", msg),
                    new XElement("IsRead", false));

                document.Root.Add(messageElement);
                document.Save(GetStoragePath());
            }
        }

        public string[] ReceiveMsg(string receiverID, bool purge)
        {
            DisableResponseCaching();

            if (string.IsNullOrWhiteSpace(receiverID))
            {
                return new string[0];
            }

            lock (FileLock)
            {
                XDocument document = LoadMessageDocument();

                List<XElement> receiverMessages = document.Root
                    .Elements("Message")
                    .Where(message =>
                        string.Equals(
                            (string)message.Element("ReceiverID"),
                            receiverID.Trim(),
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();

                List<XElement> unreadMessages = receiverMessages
                    .Where(message => !IsMessageRead(message))
                    .ToList();

                string[] results = unreadMessages
                    .Select(FormatMessage)
                    .ToArray();

                if (purge)
                {
                    foreach (XElement message in receiverMessages)
                    {
                        message.Remove();
                    }
                }
                else
                {
                    foreach (XElement message in unreadMessages)
                    {
                        message.SetElementValue("IsRead", true);
                    }
                }

                document.Save(GetStoragePath());
                return results;
            }
        }

        private static bool IsMessageRead(XElement message)
        {
            bool isRead;
            return bool.TryParse(
                        (string)message.Element("IsRead"),
                        out isRead)
                    && isRead;
        }

        private static string FormatMessage(XElement message)
        {
            string senderID = (string)message.Element("SenderID") ?? "";
            string timestamp = (string)message.Element("Timestamp") ?? "";
            string text = (string)message.Element("Text") ?? "";

            return "From: " + senderID
                + " | Sent: " + timestamp
                + " | Message: " + text;
        }

        private static XDocument LoadMessageDocument()
        {
            string path = GetStoragePath();
            string directory = Path.GetDirectoryName(path);

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(path))
            {
                XDocument newDocument =
                    new XDocument(new XElement("Messages"));

                newDocument.Save(path);
                return newDocument;
            }

            XDocument document = XDocument.Load(path);
            if (document.Root == null
                || document.Root.Name != "Messages")
            {
                document =
                    new XDocument(new XElement("Messages"));
            }

            return document;
        }

        private static string GetStoragePath()
        {
            string path =
                HostingEnvironment.MapPath("~/App_Data/Messages.xml");

            if (string.IsNullOrWhiteSpace(path))
            {
                throw new InvalidOperationException(
                    "The Messages.xml storage path could not be located.");
            }

            return path;
        }

        public string Ping()
        {
            return "Service is running";
        }
    }
}