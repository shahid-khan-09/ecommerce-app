using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm.Utility;
using ecomm_practice_3rd.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ecomm_practice_3rd.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =SD.Role_Admin)]
    public class UserController : Controller
    {
       
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public UserController(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;  //initialize
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            var userList = _context.ApplicationUsers.ToList();  //it give list of all users from "AspNetUser"
            var roleList = _context.Roles.ToList();  // Roles comes from "AspNetRole"
            var userRole = _context.UserRoles.ToList();  //User&Roles comes from "AspNetUserRole"
            //loop
            foreach (var user in userList)  //userList is a collection  | user is a temporary variable
            {
                var roleId = userRole.FirstOrDefault(u => u.UserId == user.Id).RoleId;   //check the user and fetch its roleID
                user.Role = roleList.FirstOrDefault(r => r.Id == roleId).Name;  //check the roleID and fetch the roleName
                if (user.CompanyId == null)    //if company of user is null/ means individual user
                {
                    user.Company = new Company()
                    {
                        Name = ""   //empty object|string | show no error or null ,just show empty space when dataTable show data
                    };
                }
                if (user.CompanyId != null)  //user have company
                {
                    user.Company = new Company()  //initialize new object
                    {
                        Name = _unitOfWork.Company.Get(Convert.ToInt32(user.CompanyId)).Name //show name of company instead of showing their id's
                    };
                }

            }

            //Remove Admin role user
            var adminUser = userList.FirstOrDefault(u => u.Role == SD.Role_Admin);  //find admin in userList and inject in adminUser variable
            userList.Remove(adminUser);
            return Json(new { data = userList });
        }
        [HttpPost]   // Used to submit data in the request body (commonly for create/update operations)
        public IActionResult LockUnlock([FromBody] string id)  //[FromBody]=data Comes From_Js | put data of js inside "id" variable
        {
            bool isLocked = false;   //show further that user is lock or not..?

            var userInDb = _unitOfWork.ApplicationUser.FirstOrDefault(u => u.Id == id);  //check AspNetUser's id  with new variable id

            if (userInDb == null)   //id can't found in AspNetUser (database)
            {
                return Json(new { success = false, message = "Something went wrong while lock and unlock user !!!" });  //show error
            }

            if (userInDb != null && userInDb.LockoutEnd > DateTime.Now) // if user id found && userLockDate is greater than present date means user still Locked
            {//now way 0f unlock user
                userInDb.LockoutEnd = DateTime.Now;  // change the lock date from future to present
                isLocked = false;   //it confirm that user isn't lock
            }

            else
            {
                userInDb.LockoutEnd = DateTime.Now.AddYears(100);  // Add 100 years with present date (04/04/2026__04/04/2126)
                isLocked = true;  //confirm that user is lock
            }
            _context.SaveChanges();
            return Json(new
            {
                success = true,
                message = isLocked == true ?   //here we use ternary operator
                "User Successfully Lock" : "User Successfully Unlock"
            });
        }
        #endregion

    }
}

