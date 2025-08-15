using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace hpp_webhook.Controllers
{
    public class WebhookController : Controller
    {
        private readonly string _encryptionKey = "mysamplepankeyforencryption11111";
        private readonly string _encryptionIV = "01,88,56,88,78,24,37,68,36,15,99,70,58,96,52,20";

        // GET: Webhook
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Portal(string vin = "6233123412341234")
        {
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Receive()
        {
            try
            {
                string payload;
                using(var reader = new StreamReader(Request.InputStream))
                {
                    payload = reader.ReadToEnd();
                }

                var serializer = new JavaScriptSerializer();
                var jsonData = serializer.Deserialize<Dictionary<string, object>>(payload);

                if (jsonData.TryGetValue("PAN", out object encryptedObj) && encryptedObj is string encryptedData)
                {
                    string decrypted = decrypt(encryptedData);
                    jsonData["PAN"] = decrypted;

                    //for testing lang recommended for production to store in a secure location
                    System.Web.HttpContext.Current.Application["LatestPAN"] = decrypted;
                }

                return new HttpStatusCodeResult(200);
            }catch(Exception ex)
            {
                return new HttpStatusCodeResult(500, "Internal Server Error: " + ex.Message);
            }
          
        }

        [HttpGet]
        public JsonResult GetLatestPan()
        {
            // For testing lang
            string pan = System.Web.HttpContext.Current.Application["LatestPAN"] as string;
            if (!string.IsNullOrEmpty(pan))
            {
                System.Web.HttpContext.Current.Application.Remove("LatestPAN");
                return Json(new { pan }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { pan = (string)null }, JsonRequestBehavior.AllowGet);
        }

        private string decrypt(string data)
        {
            byte[] cipherBytes = StringToByte(data);
            byte[] key = System.Text.Encoding.UTF8.GetBytes(_encryptionKey);
            byte[] iv = _encryptionIV.Split(',').Select(byte.Parse).ToArray();

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                using (var msDecrypt = new MemoryStream(cipherBytes))
                using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (var srDecrypt = new StreamReader(csDecrypt))
                {
                    return srDecrypt.ReadToEnd();
                }
            }
        }

        private byte[] StringToByte(string encryptedData)
        {
            int NumberChars = encryptedData.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(encryptedData.Substring(i, 2), 16);
            }
            return bytes;
        }
    }
}