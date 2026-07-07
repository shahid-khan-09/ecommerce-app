using ecomm.DataAccess.Repository;
using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ecomm_practice_3rd.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =SD.Role_Admin + "," + SD.Role_Employee)]
    public class CoverTypeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public CoverTypeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Upsert(int? id)
        {
            CoverType coverType = new CoverType();
            if (id == null) return View(coverType);  //create
            coverType = _unitOfWork.CoverType.Get(id.GetValueOrDefault());  //edit
            if (coverType== null) return NotFound();
            return View(coverType);
        }
        [HttpPost]
        public IActionResult Upsert(CoverType coverType)
        {
            if (coverType == null) return NotFound();
            if (!ModelState.IsValid) return View(coverType);   //severside validation when javascript is disabled
            if (coverType.Id == 0)
                _unitOfWork.CoverType.Add(coverType);    //save
            else
                _unitOfWork.CoverType.Update(coverType);  //update
            _unitOfWork.save();
            return RedirectToAction(nameof(Index));
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            var covertypeList = _unitOfWork.CoverType.GetAll();
            return Json(new { data = covertypeList });

        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var covertypeindb = _unitOfWork.CoverType.Get(id);
            if (covertypeindb == null)
                return Json(new { success = false, message = "Wanna to Delete Data...!!" });
            _unitOfWork.CoverType.Remove(covertypeindb);
            _unitOfWork.save();
            return Json(new { success = true, message = "Data Deleted Successfully..." });
        }


        #endregion
    }
}
