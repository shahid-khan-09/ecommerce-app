using ecomm.DataAccess.Repository;
using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm.Utility;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ecomm_practice_3rd.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class AllOrder : Controller
    {
        private readonly IUnitOfWork _unitOfWork;   //iunitofwork is interface between controller and repository
        public AllOrder(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Details(int id)
        {

            var orderDetailList = _unitOfWork.OrderDetail.GetAll(
                u => u.OrderHeaderId == id,
                includeProperties: "Product"
            );

            return View(orderDetailList);
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var allObj = _unitOfWork.OrderHeader.GetAll(includeProperties: "ApplicationUser");
            return Json(new { data = allObj });
        }
        public IActionResult DateWiseOrder(DateTime? fromDate, DateTime? toDate, string status)
        {

            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
            ViewBag.Status = status;

            var orderList = _unitOfWork.OrderHeader.GetAll(
                u => (fromDate == null || u.OrderDate.Date >= fromDate) &&
                     (toDate == null || u.OrderDate.Date <= toDate) &&
                     (string.IsNullOrEmpty(status) || status == "Please Select Status" || u.OrderStatus == status),
                includeProperties: "ApplicationUser"
            );

            return View(orderList);
        }
        public IActionResult MonthlyOrder(int month)
        {
            var currentYear = DateTime.Now.Year;
            var orders = _unitOfWork.OrderHeader.GetAll(
                u => u.OrderDate.Year == currentYear,
                includeProperties: "ApplicationUser"
            ).OrderBy(u => u.OrderDate).ToList();

            // Ye line zaroori hai loop control karne ke liye
            ViewBag.SelectedMonth = month;

            if (month > 0)
            {
                ViewBag.MonthName = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);
                // Filter yahan karne ki zarurat nahi hai, View ka loop handle kar lega
            }
            else
            {
                ViewBag.MonthName = "All Months";
            }

            return View(orders);
        }


        // Reorder - logged in user ke orders
        public IActionResult Reorder()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims == null) return RedirectToAction("Index", "Home");

            var orders = _unitOfWork.OrderHeader.GetAll(
                u => u.ApplicationUserId == claims.Value,
                includeProperties: "ApplicationUser"
            ).OrderByDescending(u => u.OrderDate).Take(5).ToList();

            return View(orders);
        }

        public IActionResult ReorderDetails(int id)
        {
            var orderDetailList = _unitOfWork.OrderDetail.GetAll(
                u => u.OrderHeaderId == id,
                includeProperties: "Product"
            );
            return View(orderDetailList);
        }
        public IActionResult ReorderNow(int id)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims == null) return RedirectToAction("Index", "Home", new { area = "" });

            // clear the cart  
            var existingCartItems = _unitOfWork.ShoppingCart
                .GetAll(sc => sc.ApplicationUserId == claims.Value)
                .ToList();

            if (existingCartItems.Any())
            {
                _unitOfWork.ShoppingCart.RemoveRange(existingCartItems);
                _unitOfWork.save();
            }

            // Us order ke products fetch karo
            var orderDetails = _unitOfWork.OrderDetail.GetAll(
                u => u.OrderHeaderId == id,
                includeProperties: "Product"
            ).ToList();

            // Sirf us order ke products cart mein add karo
            foreach (var item in orderDetails)
            {
                var cartObj = new ShoppingCart()
                {
                    ProductId = item.ProductId,
                    ApplicationUserId = claims.Value,
                    Count = item.Count
                };
                _unitOfWork.ShoppingCart.Add(cartObj);
            }
            _unitOfWork.save();

            //Session update karo
            var count = _unitOfWork.ShoppingCart
                .GetAll(sc => sc.ApplicationUserId == claims.Value)
                .ToList().Count;
            HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);

            //  Summary pe redirect
            return RedirectToAction("Index", "Cart", new { area = "Customer" });
        }
    }
}