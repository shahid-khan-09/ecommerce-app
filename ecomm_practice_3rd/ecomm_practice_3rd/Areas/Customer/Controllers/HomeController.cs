using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm.Models.ViewModel;
using ecomm.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace ecomm_practice_3rd.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;   //convert userid into claimsIdentity
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);  // find unique user id  in idcard
            if (claims != null)  //if user logged in
            {
                var count = _unitOfWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value).ToList().Count;  //fetch all the product from shopping cart if user logged in and count the product
                HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);   //save count no. in session
            }

            var productList = _unitOfWork.Product.GetAll();  //show all productList on frontPage of HomeController

            /////////
            // Check karo ki is user ke liye koi shared cart token hai
            var claimCheck = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claimCheck != null)
            {
                var pendingShare = _unitOfWork.ShareCartToken
    .FirstOrDefault(t => t.UserId == claimCheck.Value, includeProperties: "Owner");

                if (pendingShare != null)
                {
                    ViewBag.SharedCartToken = pendingShare.Token;
                    ViewBag.SharedByUser = pendingShare.Owner?.Name ?? pendingShare.Owner?.Email ?? "Someone";
                }
            }
            ////////
            return View(productList);
            // return View();
        }
        public IActionResult Details(int id)
        {
            /// paste from Index
            var claimsIdentity = (ClaimsIdentity)User.Identity;   //convert userid into claimsIdentity
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);  // find unique user id  in idcard
            if (claims != null)  //if user logged in
            {
                var count = _unitOfWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value).ToList().Count;  //fetch all the product from shopping cart if user logged in and count the product
                HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);   //save count no. in session
            }
            ///

            var productInDb = _unitOfWork.Product.FirstOrDefault(p => p.Id == id,
             includeProperties: "Category,CoverType");
            if (productInDb == null) return NotFound();

            var shoppingCart = new ShoppingCart()
            {
                Product = productInDb,  //show product's details
                ProductId = id    //show product's id
            };
            return View(shoppingCart);
        }
        [HttpPost]
        [Authorize]
        public IActionResult Details(ShoppingCart shoppingCart)    // ---->  Code of ADD TO CART (Need==> userId & Details  |   productId & Details  |Login)
        {
            shoppingCart.Id = 0;
            if (ModelState.IsValid)
            {
                var claimIdentity = (ClaimsIdentity)(User.Identity);    //(User.Identity=> hold user's details)  |  (ClaimsIdentity==> provide the info of user to identity)
                var claims = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);  //to find the id of particular user
                if (claims == null) return NotFound(); //optional

                shoppingCart.ApplicationUserId = claims.Value;  // Assign the ID of the logged-in user to the shopping cart
                                                                // claims.Value=insidevalue= user.id 
                var shoppingCartInDb = _unitOfWork.ShoppingCart.FirstOrDefault
                    (sc => sc.ApplicationUserId == claims.Value && sc.ProductId == shoppingCart.ProductId);   //check if there same product already exist in the cart for this specific user specific user
                if (shoppingCartInDb == null)
                    _unitOfWork.ShoppingCart.Add(shoppingCart);  //Add new product in cart\

                else
                    shoppingCartInDb.Count += shoppingCart.Count;  //add product but increase quantity of same product that exist in cart
                _unitOfWork.save();
                return RedirectToAction("Index");

            }
            // Retrieve product details including Category and CoverType
            // from the database using the Product ID to repopulate the view in case of an error.

            else    //(id modelState is not Valid)
            {
                var productInDb = _unitOfWork.Product.FirstOrDefault(p => p.Id == shoppingCart.Id,
           includeProperties: "Category,CoverType");
                if (productInDb == null) return NotFound();

                var shoppingCartEdit = new ShoppingCart()
                {
                    Product = productInDb,  //show product's details
                    ProductId = shoppingCart.Id   //show product's id
                };
                return View(shoppingCartEdit);
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new { data = _unitOfWork.Product.GetAll() });
        }
        #endregion

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
