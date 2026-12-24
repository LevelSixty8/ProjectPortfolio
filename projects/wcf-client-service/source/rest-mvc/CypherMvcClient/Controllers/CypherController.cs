using CypherMvcClient.Models;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace CypherMvcClient.Controllers
{
    public class CypherController : Controller
    {
        private const string ServiceBaseUrl = "http://localhost:58572/Service1.svc/";

        public ActionResult Sender()
        {
            return View(new CypherViewModel());
        }

        [HttpPost]
        public async Task<ActionResult> Sender(CypherViewModel model)
        {
            try
            {
                model.Result = await CallCypherService("enc", model.InputText, model.Seed);
            }
            catch (Exception ex)
            {
                model.ErrorMessage = "Error calling encryption service: " + ex.Message;
            }

            return View(model);
        }

        public ActionResult Receiver(string inputText, int? seed)
        {
            return View(new CypherViewModel
            {
                InputText = inputText,
                Seed = seed ?? 2
            });
        }

        [HttpPost]
        public async Task<ActionResult> Receiver(CypherViewModel model)
        {
            try
            {
                model.Result = await CallCypherService("dec", model.InputText, model.Seed);
            }
            catch (Exception ex)
            {
                model.ErrorMessage = "Error calling decryption service: " + ex.Message;
            }

            return View(model);
        }

        private static async Task<string> CallCypherService(string route, string text, int seed)
        {
            string safeText = HttpUtility.UrlEncode(text ?? "");
            string url = ServiceBaseUrl + route + "?text=" + safeText + "&seed=" + seed;

            using (HttpClient client = new HttpClient())
            {
                string jsonResult = await client.GetStringAsync(url);

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                return serializer.Deserialize<string>(jsonResult);
            }
        }
    }
}
