using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ecomm_practice_3rd.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class CompanyController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public CompanyController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new { data = _unitOfWork.Company.GetAll() });
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var companyIndb = _unitOfWork.Company.Get(id);
            if (companyIndb == null)
                return Json(new { success = false, message = "unable to delete data" });
            _unitOfWork.Company.Remove(companyIndb);

            _unitOfWork.save();
            return Json(new { success = true, message = "Deletion Process Successfully...🫳🏽" });
        }

        #endregion
        public IActionResult Upsert(int? id)
        {
            Company company = new Company();
            if (id == null) return View(company);  //create
            company = _unitOfWork.Company.Get(id.GetValueOrDefault());   //edit
            if (company == null) return NotFound();
            return View(company);
        }
        [HttpPost]
        public IActionResult Upsert(Company company)
        {
            if (company == null) return NotFound();
            if (!ModelState.IsValid) return View(company);
            if (company.Id == 0)
                _unitOfWork.Company.Add(company);  //save
            else
                _unitOfWork.Company.Update(company); //update
            _unitOfWork.save();
            return RedirectToAction(nameof(Index));
        }
    }
}
