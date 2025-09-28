using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;
using RazorPayIntegration.Models;

namespace RazorPayIntegration.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult InitiateOrder(OrderEntity orderDetails)
        {
            if (orderDetails == null)
            {
                // Handle error, e.g. show validation message
                return View("Error");
            }

            string key = "rzp_test_RMrv0Sek02wxXo";
            string secret = "Qzu72Fn8v1LiTNYzOk0wUWoB";
            Random random = new Random();
            string TransactionId = random.Next(0, 1000000).ToString();
            Dictionary<string, object> input = new Dictionary<string, object>();
            input.Add("amount", Convert.ToDecimal(orderDetails.Amount) * 100);
            input.Add("currency", "INR");
            input.Add("receipt", TransactionId);
            RazorpayClient client = new RazorpayClient(key, secret);
            Order order = client.Order.Create(input);

            ViewBag.OrderId = order["id"].ToString();

            return View("Payment", orderDetails);
        }

        [HttpPost]
        public IActionResult Payment(string razorpay_payment_id, string razorpay_order_id,string razorpay_signature)
        {
            Dictionary<string, string> attributes = new Dictionary<string, string>();
            attributes.Add("razorpay_payment_id", razorpay_payment_id);
            attributes.Add("razorpay_order_id", razorpay_order_id);
            attributes.Add("razorpay_signature", razorpay_signature);
            Utils.verifyPaymentLinkSignature(attributes);
            OrderEntity orderEntity = new OrderEntity();
            {
                orderEntity.TransactionId = razorpay_payment_id;
                orderEntity.OrderId = razorpay_order_id;
            }
            return View("PaymentSuccess",orderEntity);
        }
    }
}
