using ecomm.DataAccess.Repository.IRepository;
using ecomm.Models;
using ecomm.Models.ViewModel;
using ecomm.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Storage.Json;

namespace ecomm_practice_3rd.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ProductController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;   //is a path , it show path to server that where to save the image
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Upsert(int? id)
        {
            ProductVM productVM=new ProductVM()
            {
                Product= new Product(),
                CategoryList=_unitOfWork.Category.GetAll().Select(cl=> new SelectListItem()
                {
                    Text=cl.Name,   
                    Value=cl.Id.ToString()
                }),
                CoverTypeList=_unitOfWork.CoverType.GetAll().Select(cl=>new SelectListItem()
                {
                    Text=cl.Name,
                    Value=cl.Id.ToString()
                })
            };
            if (id == null) return View(productVM);   //Create
            productVM.Product=_unitOfWork.Product.Get(id.GetValueOrDefault());
            if (productVM.Product == null) return BadRequest();
            return View(productVM);

        }
        [HttpPost]
        public IActionResult Upsert(ProductVM productVM)
        {
            if (ModelState.IsValid)
            {
                var webRootPath = _webHostEnvironment.WebRootPath;  //WebRootPath show the exact location to server in wwwroot to save the image that is uploaded

                var files = HttpContext.Request.Form.Files;  // In(.Request) when user upload image and submit it, so a Request go to the server

                // (.Form.Files) then server check if there is file attach with HttpRequest

                if (files.Count > 0)    //run code inside braces if images ara upload more than 0  | Server side validation
                {
                    var FileName = Guid.NewGuid().ToString();  //GUID = Global Unique identifier. | Generate random name with no Duplicacy and name is b/w 0-9 & a-f and us e Hyphens(-)

                    var extension = Path.GetExtension(files[0].FileName);  //files[0]=Pick 1st file  | FileName = Show imageName |  Path.GetExtension = take extension of image

                    var uploads = Path.Combine(webRootPath, @"images/products"); //webRootPath = path of wwwroot  | images/products = exact location of where to save images  |  Path.Combine =combine the both path work as bridge

                    if (productVM.Product.Id != 0)   //if id=0 => create | id=3,1,2=> update
                    {
                        var imageExists = _unitOfWork.Product.Get(productVM.Product.Id).ImageUrl;   //fetch the product id and image url whom to edit

                        productVM.Product.ImageUrl = imageExists;  //if there is no 'insertionOf' new image so this code take url of old one and 'save'
                    }

                    if (productVM.Product.ImageUrl != null)  //if url is already available | url !=null =>goInside | url=null => skip the brace's code
                    {
                        var imagePath = Path.Combine(webRootPath, productVM.Product.ImageUrl.Trim('\\'));  //combine with wwwroot to imageUrl and remove the front-slash from imageurl


                        /* Delete Procedure*/
                        if (System.IO.File.Exists(imagePath))  //is there is any image exist on this path
                        {
                            System.IO.File.Delete(imagePath);  //delete the image/file if exist 
                        }
                    }
                    //make new file in Physical folder
                    using (var fileStream = new FileStream(Path.Combine(uploads,  //fileStream= handler=> inject binaryData of image into folder  |uploads=location | filename+extension=abc.jpg
                        FileName + extension), FileMode.Create))    //fileMode = Instruction  create= empty box
                    {
                        files[0].CopyTo(fileStream);  //now image is inject into the folder   | copy user's image into box through filestream

                    }

                    productVM.Product.ImageUrl = @"\images\products\" + FileName + extension;          //actual address will save in ImageUrl
                }
                else  //if user change other things except image so it insert old image to prevent from crash
                {
                    var imageExists = _unitOfWork.Product.Get(productVM.Product.Id).ImageUrl;  //
                    productVM.Product.ImageUrl = imageExists;    //if there is no 'insertionOf' new image so this code take url of old one and 'save'
                }
                if (productVM.Product.Id == 0)
                    _unitOfWork.Product.Add(productVM.Product);   //save
                else
                    _unitOfWork.Product.Update(productVM.Product);   //update
                _unitOfWork.save();
                return RedirectToAction("Index");

            }
            else    //second time dropdown list show for PostMethod
            {
                productVM = new ProductVM()
                {
                    Product = new Product(),
                    CategoryList = _unitOfWork.Category.GetAll().Select(cl => new SelectListItem()
                    {
                        Text = cl.Name,
                        Value = cl.Id.ToString()  //"ToString" = only pass String data
                    }),
                    CoverTypeList = _unitOfWork.CoverType.GetAll().Select(ct => new SelectListItem()
                    {
                        Text = ct.Name,                 //"Text" =Data text field  |"Value" =Data Value Field
                        Value = ct.Id.ToString()  //"ToString" = only pass String data
                    })

                };
                if (productVM.Product.Id != 0)
                {
                    productVM.Product = _unitOfWork.Product.Get(productVM.Product.Id);// to fetch the old record from database and copy it into productVm
                    if (productVM.Product == null) return NotFound();
                }
                return View(productVM);   ////show Upsert (Create/Edit) page to user

            }
        }

        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new { data = _unitOfWork.Product.GetAll() });
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var productIndb = _unitOfWork.Product.Get(id);
            if (productIndb == null)
                return Json(new { success = false, message = "Unable to delete data....💀" });
            //image delete process
            var webRootPath = _webHostEnvironment.WebRootPath;   //this line have path of image
            var imagePath = Path.Combine(webRootPath, productIndb.ImageUrl.Trim('\\'));   //combine the path | productindb= use here because it have the image that present in folder
            if (System.IO.File.Exists(imagePath))
            {
                System.IO.File.Delete(imagePath);
            }

            //**remove record from database**//
            _unitOfWork.Product.Remove(productIndb);
            _unitOfWork.save();
            return Json(new { success = true, message = "Data Deleted Successfully..👍" });
        }

        #endregion
    }
}
