using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm.Models.ViewModel;
using ecomm.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Stripe;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace ecomm_practice_3rd.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class CartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private static bool isEmailConfirm = false;  //Check if email is confirm of not?
        private readonly IEmailSender _emailSender;  //is a interface used to send email
        private readonly UserManager<IdentityUser> _userManager; //Handle user Account Management
        private readonly SmsSettings _smsSettings;
        public CartController(IUnitOfWork unitOfWork, IEmailSender emailSender, UserManager<IdentityUser> userManager, IOptions<SmsSettings> smsSettings)
        {
            _unitOfWork = unitOfWork;
            _emailSender = emailSender;
            _userManager = userManager;
            _smsSettings = smsSettings.Value;
        }
        [BindProperty]  // Automatically bind form data from View to this property
        public ShoppingCartVM ShoppingCartVM { get; set; }  // Property to hold ShoppingCart ViewModel in Controller  | to auto. & directly access vm in controller

        public IActionResult Index()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims == null)
            {
                ShoppingCartVM = new ShoppingCartVM()
                {
                    ListCart = new List<ShoppingCart>()
                };
                ViewBag.AllUsers = new List<ecomm.Models.ApplicationUser>(); // sirf yeh ek line
                ViewBag.IsSharedView = false;
                return View(ShoppingCartVM);
            }
            //Refresh Cart Count
            var count = _unitOfWork.ShoppingCart.GetAll
                (sc => sc.ApplicationUserId == claims.Value).ToList().Count;    //fetch cart items of current user
            HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);  //update cart count of session -to show latest count


            // if user-loggedIN

            ShoppingCartVM = new ShoppingCartVM()
            {
                ListCart = _unitOfWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value, includeProperties: "Product"),   //fetch all the shoppingcartItem of logginUser and inject into ListCart
                OrderHeader = new OrderHeader()  //use in future for place order
            };
            ShoppingCartVM.OrderHeader.OrderTotal = 0;  //there is property of orderheader ie. OrderTotal initialize with 0  | for clean calculation
            ShoppingCartVM.OrderHeader.ApplicationUser = _unitOfWork.ApplicationUser
                .FirstOrDefault(au => au.Id == claims.Value);   //fetch detail of current logged user for place order
            foreach (var list in ShoppingCartVM.ListCart)
            {
                list.Price = SD.GetPriceBasedOnQuantity(list.Count, list.Product.Price, list.Product.Price50, list.Product.Price100);  // for perfect calculation of price according to quantity of every cart
                ShoppingCartVM.OrderHeader.OrderTotal += (list.Price * list.Count);  //update total of OrderHeader and make total of everyProduct(Price X count)

                if (list.Product.Description.Length > 100)
                {
                    list.Product.Description = list.Product.Description.Substring(0, 99) + "...";  //length of description 
                }
            }
            // EMAIL CONFIRM....   -->>>>>>>>>>>>>>>>>>>>> Specially Use for Display Notification on UI User Notification
            if (!isEmailConfirm)
            {
                ViewBag.EmailMessage = "Email has sent kindly verify your email...!!";   //ViewBag= To Display information
                ViewBag.EmailCSS = "text-success";                                      //Scope of ViewBag= Action to view
                isEmailConfirm = false;
            }
            else
            {
                ViewBag.EmailMessage = "Email must be confirm for authorize customer!!";
                ViewBag.EmailCSS = "text-danger";
            }
            ///***
            ViewBag.AllUsers = _unitOfWork.ApplicationUser
            .GetAll(u => u.Id != claims.Value)
            .ToList();

            ViewBag.IsSharedView = false;
            return View(ShoppingCartVM);
        }

        [HttpPost]
        [ActionName("Index")]
        public async Task<IActionResult> IndexPost()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            // User nikal rahe hain database se
            var user = _unitOfWork.ApplicationUser.FirstOrDefault(au => au.Id == claims.Value);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Email Empty !!!");
            }
            else
            {
                // 1. Token aur Callback URL generate karna (Old Logic)
                var userId = await _userManager.GetUserIdAsync(user);
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = userId, code = code },
                    protocol: Request.Scheme);

                // 2. Email bhejna (Naya Async Tarika - Par rasta purana Gmail hi hai)
                await _emailSender.SendEmailAsync(user.Email, "Confirm your email",
                    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                TempData["success"] = "Verification email sent. Please check your inbox.";
            }

            return RedirectToAction("Index");
        }



        public IActionResult plus(int id)
        {
            var cart = _unitOfWork.ShoppingCart.Get(id);   // find cart
            cart.Count += 1;                 //if exist do count add
            _unitOfWork.save();
            return RedirectToAction(nameof(Index));

        }
        public IActionResult minus(int id)
        {
            var cart = _unitOfWork.ShoppingCart.Get(id);       //find id/cart
            if (cart.Count == 1)   //if 1
                cart.Count = 1;   //remain 1
            else
                cart.Count -= 1;    //else minus
            _unitOfWork.save();
            return RedirectToAction(nameof(Index));

        }
        public IActionResult delete(int id)
        {
            var cart = _unitOfWork.ShoppingCart.Get(id);  //find cart
            _unitOfWork.ShoppingCart.Remove(cart);   //remove
            _unitOfWork.save();  //update the record
            return RedirectToAction(nameof(Index));     //return to index
        }

        public IActionResult summary(List<int> selectedItems)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            ShoppingCartVM = new ShoppingCartVM()
            {
                ListCart = _unitOfWork.ShoppingCart.GetAll(
                    sc => sc.ApplicationUserId == claims.Value,
                    includeProperties: "Product"),
                OrderHeader = new OrderHeader()
            };

            // ✅ Agar selectedItems aaya hai URL se, toh filter karo
            // ✅ Agar nahi aaya (Reorder se aaye ho), toh SARE items lo
            if (selectedItems != null && selectedItems.Any())
            {
                ShoppingCartVM.ListCart = ShoppingCartVM.ListCart
                    .Where(x => selectedItems.Contains(x.ProductId));
                ViewBag.SelectedItems = selectedItems;
            }
            else
            {
                // Reorder case - sare cart items select maano
                ViewBag.SelectedItems = ShoppingCartVM.ListCart
                    .Select(x => x.ProductId).ToList();
            }

            ShoppingCartVM.OrderHeader.ApplicationUser = _unitOfWork.ApplicationUser
                .FirstOrDefault(au => au.Id == claims.Value);

            foreach (var list in ShoppingCartVM.ListCart)
            {
                list.Price = SD.GetPriceBasedOnQuantity(
                    list.Count, list.Product.Price,
                    list.Product.Price50, list.Product.Price100);
                ShoppingCartVM.OrderHeader.OrderTotal += (list.Price * list.Count);

                if (list.Product.Description.Length > 100)
                    list.Product.Description = list.Product.Description.Substring(0, 99) + "...";
            }

            ShoppingCartVM.OrderHeader.Name = ShoppingCartVM.OrderHeader.ApplicationUser.Name;
            ShoppingCartVM.OrderHeader.StreetAddress = ShoppingCartVM.OrderHeader.ApplicationUser.StreetAddress;
            ShoppingCartVM.OrderHeader.City = ShoppingCartVM.OrderHeader.ApplicationUser.City;
            ShoppingCartVM.OrderHeader.State = ShoppingCartVM.OrderHeader.ApplicationUser.State;
            ShoppingCartVM.OrderHeader.PostalCode = ShoppingCartVM.OrderHeader.ApplicationUser.PostalCode;
            ShoppingCartVM.OrderHeader.PhoneNumber = ShoppingCartVM.OrderHeader.ApplicationUser.PhoneNumber;

            return View(ShoppingCartVM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("summary")]
        public IActionResult summaryPost(string stripeToken, List<int> selectedItems)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims == null) return NotFound();

            // 🔴 Get user
            var user = _unitOfWork.ApplicationUser
                .FirstOrDefault(au => au.Id == claims.Value);

            // 🔴 Get cart items
            var cartItems = _unitOfWork.ShoppingCart
                .GetAll(sc => sc.ApplicationUserId == claims.Value, includeProperties: "Product")
                .ToList();

            // No selection
            if (selectedItems == null || !selectedItems.Any())    // LINQ
            {
                TempData["error"] = "Please select at least one item";
                return RedirectToAction(nameof(Index));
            }

            // Selected items
            var selectedCart = cartItems
                .Where(x => selectedItems.Contains(x.ProductId))
                .ToList();
            //Remained items
            var remainingCart = cartItems
                .Where(x => !selectedItems.Contains(x.ProductId))  //contain = check there's something inside list or not..| find Product
                .ToList();

            // 
            if (ShoppingCartVM.OrderHeader == null)
                ShoppingCartVM.OrderHeader = new OrderHeader();

            // user link
            ShoppingCartVM.OrderHeader.ApplicationUser = user;
            ShoppingCartVM.OrderHeader.ApplicationUserId = claims.Value;

            // if user don't fill address, then fetch the address of logged in user
            ShoppingCartVM.OrderHeader.Name ??= user.Name;  //??   Null Coalescing Assignment Operator
            ShoppingCartVM.OrderHeader.PhoneNumber ??= user.PhoneNumber;
            ShoppingCartVM.OrderHeader.StreetAddress ??= user.StreetAddress;
            ShoppingCartVM.OrderHeader.City ??= user.City;
            ShoppingCartVM.OrderHeader.State ??= user.State;
            ShoppingCartVM.OrderHeader.PostalCode ??= user.PostalCode;

            // if database is null so N/A prevent from crash
            ShoppingCartVM.OrderHeader.City ??= "N/A";
            ShoppingCartVM.OrderHeader.StreetAddress ??= "N/A";
            ShoppingCartVM.OrderHeader.Name ??= "Customer";


            ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusPending;
            ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusPending;
            ShoppingCartVM.OrderHeader.OrderDate = DateTime.Now;
            ShoppingCartVM.OrderHeader.OrderTotal = 0;

            _unitOfWork.OrderHeader.Add(ShoppingCartVM.OrderHeader);
            _unitOfWork.save();

            // ADD ORDER DETAILS
            foreach (var item in selectedCart)
            {
                item.Price = SD.GetPriceBasedOnQuantity(
                    item.Count,
                    item.Product.Price,
                    item.Product.Price50,
                    item.Product.Price100);

                ShoppingCartVM.OrderHeader.OrderTotal += (item.Price * item.Count);

                OrderDetail detail = new OrderDetail()
                {
                    OrderHeaderId = ShoppingCartVM.OrderHeader.Id,
                    ProductId = item.ProductId,
                    Price = item.Price,
                    Count = item.Count
                };

                _unitOfWork.OrderDetail.Add(detail);
            }

            _unitOfWork.save();

            // REMOVE SELECTED ITEMS ONLY
            _unitOfWork.ShoppingCart.RemoveRange(selectedCart);
            _unitOfWork.save();

            // SESSION UPDATE
            HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, remainingCart.Count);

            //  STRIPE
            if (stripeToken == null)
            {
                ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusDelayPayment;
                ShoppingCartVM.OrderHeader.PaymentDueDate = DateTime.Now.AddDays(30);
                ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusApproved;
            }
            else
            {
                var options = new ChargeCreateOptions()
                {
                    Amount = Convert.ToInt32(ShoppingCartVM.OrderHeader.OrderTotal),
                    Currency = "usd",
                    Description = "Order Id :" + ShoppingCartVM.OrderHeader.Id,
                    Source = stripeToken
                };

                var service = new ChargeService();
                Charge charge = service.Create(options);

                if (charge.BalanceTransactionId == null)
                    ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusRejected;
                else
                    ShoppingCartVM.OrderHeader.TransactionId = charge.BalanceTransactionId;

                if (charge.Status.ToLower() == "succeeded")
                {
                    ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusApproved;
                    ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusApproved;
                }
            }

            _unitOfWork.save();

            return RedirectToAction("OrderConfirmation", new { id = ShoppingCartVM.OrderHeader.Id });
        }

        public async Task<IActionResult> OrderConfirmation(int id)
        {

            var orderHeader = _unitOfWork.OrderHeader.FirstOrDefault(u => u.Id == id, includeProperties: "ApplicationUser");
            var orderDetails = _unitOfWork.OrderDetail.GetAll(u => u.OrderHeaderId == id, includeProperties: "Product").ToList();

            if (orderHeader == null) return View(id);


            StringBuilder emailBody = new StringBuilder();
            emailBody.Append("<div style='font-family: sans-serif; padding: 20px; border: 1px solid #eee;'>");
            emailBody.Append($"<h2>Order Details (Order #{id})</h2>");
            emailBody.Append($"<p>Customer Name: <strong>{orderHeader.Name}</strong></p>");
            //html table
            emailBody.Append("<table border='1' cellpadding='10' style='border-collapse: collapse; width: 100%;'>");
            emailBody.Append("<tr style='background-color: #f2f2f2;'><th>Product</th><th>Price</th><th>Quantity</th><th>Total</th></tr>");
            foreach (var item in orderDetails)
            {
                emailBody.Append($"<tr><td>{item.Product.Title}</td><td>${item.Price}</td><td>{item.Count}</td><td>${item.Price * item.Count}</td></tr>");
            }
            emailBody.Append("</table>");
            emailBody.Append($"<h3 style='text-align: right;'>Grand Total: ${orderHeader.OrderTotal}</h3></div>");

            //email sending logic
            try
            {
                if (orderHeader.ApplicationUser != null)
                {
                    await _emailSender.SendEmailAsync(orderHeader.ApplicationUser.Email, "Order Confirmation", emailBody.ToString());
                }
            }
            catch (Exception) { }


            //voice call and sms with twilio
            try
            {
                Twilio.TwilioClient.Init(_smsSettings.AccountSid, _smsSettings.AuthToken);  //to login the id and password of twilio

                //sms logic
                StringBuilder smsBody = new StringBuilder();
                smsBody.AppendLine($"Order #{id} Confirmed!");
                smsBody.AppendLine($"Customer: {orderHeader.Name}");
                smsBody.AppendLine("--- Details ---");
                foreach (var item in orderDetails)
                {
                    smsBody.AppendLine($"- {item.Product.Title} x {item.Count}");
                }
                smsBody.AppendLine("---------------");
                smsBody.AppendLine($"Total: ${orderHeader.OrderTotal}");
                smsBody.AppendLine("Thanks for shopping!");

                //twilio call fired
                Twilio.Rest.Api.V2010.Account.MessageResource.Create(
                    body: smsBody.ToString(),
                    from: new Twilio.Types.PhoneNumber(_smsSettings.PhoneNumber),
                    to: new Twilio.Types.PhoneNumber(orderHeader.PhoneNumber)
                );

                // voice call logic

                /*string baseUrl = $"{Request.Scheme}://{Request.Host}";*/
                string baseUrl = "https://shahid-app.ngrok-free.app";  //server of twilio can connect with my pc


                Twilio.Rest.Api.V2010.Account.CallResource.Create(   //instruction for call to customer
                    twiml: new Twilio.Types.Twiml($@"
            <Response>      
               <Gather numDigits='1' action='{baseUrl}/Customer/Cart/HandleIVR?orderId={id}' method='POST' timeout='10'>
                    <Say voice='Polly.Aditi'>
                        Hello {orderHeader.Name}, order number {id} confirm karne ke liye 1 dabayein. 
                        Cancel karne ke liye 2 dabayein.
                    </Say>
                </Gather>
                <Say voice='Polly.Aditi'>Hume koi jawaab nahi mila. Shukriya.</Say>
            </Response>"),
                    from: new Twilio.Types.PhoneNumber(_smsSettings.PhoneNumber),
                    to: new Twilio.Types.PhoneNumber(orderHeader.PhoneNumber)
                );
            }
            catch (Exception ex) { }

            return View(id);
        }

        // HandleVR used to response

        [HttpPost]
        [Route("Customer/Cart/HandleIVR")]
        [IgnoreAntiforgeryToken]
        public IActionResult HandleIVR([FromQuery] int orderId)
        {
            var form = Request.Form;
            string Digits = form["Digits"];

            var orderHeader = _unitOfWork.OrderHeader.FirstOrDefault(u => u.Id == orderId);
            Twilio.TwilioClient.Init(_smsSettings.AccountSid, _smsSettings.AuthToken);

            var response = new Twilio.TwiML.VoiceResponse();

            if (Digits == "1")
            {
                response.Say("Aapka order confirm ho gaya hai. Shukriya!", voice: "Polly.Aditi");
                Twilio.Rest.Api.V2010.Account.MessageResource.Create(
                    body: $"Order #{orderId} confirm ho gaya hai.",
                    from: new Twilio.Types.PhoneNumber(_smsSettings.PhoneNumber),
                    to: new Twilio.Types.PhoneNumber(orderHeader.PhoneNumber)
                );
            }
            else if (Digits == "2")
            {
                response.Say("Aapka order cancel kar diya gaya hai. Shukriya!", voice: "Polly.Aditi");
                Twilio.Rest.Api.V2010.Account.MessageResource.Create(
                    body: $"Order #{orderId} cancel.",
                    from: new Twilio.Types.PhoneNumber(_smsSettings.PhoneNumber),
                    to: new Twilio.Types.PhoneNumber(orderHeader.PhoneNumber)
                );
            }

            return Content(response.ToString(), "text/xml");
        }





    }
}
