using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm.Utility;
using ecomm_practice_3rd.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ecomm_practice_3rd.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;   //iunitofwork is interface between controller and repository
        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }
        
        public IActionResult Upsert(int? id)
        {
            Category category=new Category();
            if (id == null) return View(category);   //create
            category = _unitOfWork.Category.Get(id.GetValueOrDefault()); //Edit
            if(category == null) return NotFound();
            return View(category);
        }
        [HttpPost]
        public IActionResult Upsert(Category category)
        {
            if (category == null) return NotFound();
            if (!ModelState.IsValid) return View(category);   //server side validation when javascript is disabled
            if (category.Id == 0)
                _unitOfWork.Category.Add(category);  //save
            else
                _unitOfWork.Category.Update(category);  //update
            _unitOfWork.save();
            return RedirectToAction(nameof(Index));

        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            var categoryList = _unitOfWork.Category.GetAll();
            return Json(new { data = categoryList });
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var categoryindb = _unitOfWork.Category.Get(id);
            if (categoryindb == null)
                return Json(new { success = false, message = "wanna to Delete Data..!!" });
            _unitOfWork.Category.Remove(categoryindb);
            _unitOfWork.save();
            return Json(new { success = true, message = "Data Deleted Successfully" });
          
        }

        #endregion
    }
}
