using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm.Models.ViewModel;
using ecomm.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ecomm_practice_3rd.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class ShareCartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ShareCartController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ─────────────────────────────────────────────────────────────
        // AJAX: Admin selects a user and clicks "Share List Cart"
        // Creates one ShareCartToken row per cart-item shared with friend
        // Returns a single share link
        // ─────────────────────────────────────────────────────────────
        [HttpPost]
        public IActionResult GenerateShareLink(string targetUserId)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims == null)
                return Json(new { success = false, message = "Not logged in." });

            string ownerId = claims.Value;

            if (ownerId == targetUserId)
                return Json(new { success = false, message = "Cannot share with yourself." });

            // Fetch admin's current cart items
            var adminCartItems = _unitOfWork.ShoppingCart
                .GetAll(sc => sc.ApplicationUserId == ownerId)
                .ToList();

            if (!adminCartItems.Any())
                return Json(new { success = false, message = "Your cart is empty." });

            // Remove old share records for this owner → friend pair (refresh)
            var oldRecords = _unitOfWork.ShareCartToken
                .GetAll(t => t.OwnerId == ownerId && t.UserId == targetUserId)
                .ToList();

            if (oldRecords.Any())
            {
                _unitOfWork.ShareCartToken.RemoveRange(oldRecords);
                _unitOfWork.save();
            }

            // Create one shared token for all items
            string sharedToken = Guid.NewGuid().ToString("N");

            foreach (var cartItem in adminCartItems)
            {
                var tokenRecord = new ShareCartToken
                {
                    ShoppingCartId = cartItem.Id,    // FK → ShoppingCart
                    UserId = targetUserId,   // Jisko share kiya
                    OwnerId = ownerId,        // Admin
                    Token = sharedToken,    // Same token for all items
                    CreatedAt = DateTime.Now
                };
                _unitOfWork.ShareCartToken.Add(tokenRecord);
            }

            _unitOfWork.save();

            var shareLink = $"{Request.Scheme}://{Request.Host}/Customer/ShareCart/View/{sharedToken}";
            return Json(new { success = true, shareLink });
        }

        // ─────────────────────────────────────────────────────────────
        // GET: Friend opens the shared link
        // Route: /Customer/ShareCart/View/{token}
        // ─────────────────────────────────────────────────────────────
        [HttpGet]
        [Route("Customer/ShareCart/View/{token}")]
        public IActionResult ViewSharedCart(string token)
        {
            var tokenRecords = _unitOfWork.ShareCartToken
                .GetAll(t => t.Token == token, includeProperties: "Owner,User")  
                .ToList();

            if (!tokenRecords.Any())
            {
                TempData["error"] = "This share link is invalid or has expired.";
                return RedirectToAction("Index", "Home", new { area = "Customer" }); 
            }

            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims == null) return Challenge();

            var firstRecord = tokenRecords.First();

            if (claims.Value != firstRecord.UserId)
            {
                TempData["error"] = "This share link was not shared with you.";
                return RedirectToAction("Index", "Home", new { area = "Customer" });
            }

            // ── Admin's cart items via ShoppingCartId FK ─────────────
            var sharedCartIds = tokenRecords.Select(t => t.ShoppingCartId).ToList();

            var adminCartItems = _unitOfWork.ShoppingCart
                .GetAll(sc => sharedCartIds.Contains(sc.Id), includeProperties: "Product")
                .ToList();

            foreach (var item in adminCartItems)
            {
                item.Price = SD.GetPriceBasedOnQuantity(
                    item.Count, item.Product.Price,
                    item.Product.Price50, item.Product.Price100);

                if (item.Product.Description?.Length > 100)
                    item.Product.Description = item.Product.Description.Substring(0, 99) + "...";
            }

            // ── Friend's own cart items ──────────────────────────────
            var myCartItems = _unitOfWork.ShoppingCart
                .GetAll(sc => sc.ApplicationUserId == claims.Value, includeProperties: "Product")
                .ToList();

            foreach (var item in myCartItems)
            {
                item.Price = SD.GetPriceBasedOnQuantity(
                    item.Count, item.Product.Price,
                    item.Product.Price50, item.Product.Price100);

                if (item.Product.Description?.Length > 100)
                    item.Product.Description = item.Product.Description.Substring(0, 99) + "...";
            }

            var vm = new ShoppingCartVM
            {
                ListCart = myCartItems,
                OrderHeader = new OrderHeader
                {
                    OrderTotal = myCartItems.Sum(x => x.Price * x.Count)
                }
            };
            ViewBag.SharedToken = token;
            ViewBag.SharedCartItems = adminCartItems;
            ViewBag.IsSharedView = true;
            ViewBag.SharedByUser = firstRecord.Owner?.Name ?? firstRecord.Owner?.Email ?? "Admin";
            ViewBag.SharedCartItems = adminCartItems;

            return View("~/Areas/Customer/Views/Cart/Index.cshtml", vm);
        }
        [HttpPost]
public IActionResult SendToAdmin(string token, List<int> selectedProductIds)
{
    var claimsIdentity = (ClaimsIdentity)User.Identity;
    var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
    if (claims == null)
        return Json(new { success = false, message = "Login karein." });

    // Token se admin ki ID nikalo
    var tokenRecord = _unitOfWork.ShareCartToken
        .FirstOrDefault(t => t.Token == token);

    if (tokenRecord == null)
        return Json(new { success = false, message = "Invalid token." });

    string adminId = tokenRecord.OwnerId;

    // Friend ki cart se selected items fetch karo
    var friendCartItems = _unitOfWork.ShoppingCart
        .GetAll(sc => sc.ApplicationUserId == claims.Value
                   && selectedProductIds.Contains(sc.ProductId),
                includeProperties: "Product")
        .ToList();

    if (!friendCartItems.Any())
        return Json(new { success = false, message = "Koi item nahi mili." });

    // Admin ki cart mein add karo
    foreach (var item in friendCartItems)
    {
        // Check karo admin ki cart mein pehle se hai ya nahi
        var existing = _unitOfWork.ShoppingCart
            .FirstOrDefault(sc => sc.ApplicationUserId == adminId
                               && sc.ProductId == item.ProductId);

        if (existing != null)
        {
            // Pehle se hai to count add karo
            existing.Count += item.Count;
        }
        else
        {
            // Nahi hai to naya add karo
            var newItem = new ShoppingCart
            {
                ApplicationUserId = adminId,
                ProductId         = item.ProductId,
                Count             = item.Count
            };
            _unitOfWork.ShoppingCart.Add(newItem);
        }
    }

    _unitOfWork.save();

    return Json(new { success = true });
}
    }
}