using BestTyping.Models;
using BestTyping.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace BestTyping.Areas.Admin.Controllers
{
    [CustomAuthorize]
    public class ManageAccountController : Controller
    {
        DataBestTypingDataContext db = new DataBestTypingDataContext();
        // GET: Admin/ManageAccount
        public ActionResult Index()
        {
            var listaccount =  db.USERs.Where(x=>x.Id != 6).ToList();
            return View(listaccount);
        }
        public ActionResult AddAccount()
        {
            return View();
        }
        public ActionResult EditAccount(int id)
        {
            var existUser = db.USERs.FirstOrDefault(x => x.Id == id);
            if(existUser == null)
                return RedirectToAction("Index");
            return View(existUser);
        }

        [HttpPost]
        public JsonResult CreateAccount(string Fullname, string Email, string Username, string Password,
                                 string Introduce, int TypeAccount, string Avatar)
        {
            try
            {
                var existUser = db.USERs.FirstOrDefault(x => x.TaiKhoan == Username || x.Email == Email);
                if (existUser != null)
                {
                    return Json(new { code = 400, msg = "Tài khoản hoặc email đã tồn tại!" });
                }

               
                DateTime now = DateTime.UtcNow;
                DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                long milliseconds = (long)(now - epoch).TotalMilliseconds;
                USER newUser = new USER
                {
                    HoTen = Fullname,
                    Email = Email,
                    TaiKhoan = Username,
                    MatKhau = BCrypt.Net.BCrypt.HashPassword(Password),
                    GioiThieu = Introduce,
                    Avatar = Avatar,
                    TypeAccount = TypeAccount,
                    IsEnable = true,
                    CreateDate = milliseconds
                };

                db.USERs.InsertOnSubmit(newUser);
                db.SubmitChanges();

                return Json(new { code = 200, msg = "Thêm tài khoản thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = "Lỗi: " + ex.Message });
            }
        }
        [HttpPost]
        public JsonResult UpdateAccount(int Id,string Fullname, string Email, string Username, string Password,
                                 string Introduce, int TypeAccount, string Avatar)
        {
            try
            {
                var existUser = db.USERs.FirstOrDefault(x => x.Id == Id);
                if (existUser == null)
                {
                    return Json(new { code = 400, msg = "Tài khoản không tồn tại!" });
                }


                DateTime now = DateTime.UtcNow;
                DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                long milliseconds = (long)(now - epoch).TotalMilliseconds;

                existUser.HoTen = Fullname;
                existUser.Email = Email;
                existUser.TaiKhoan = Username;
                existUser.MatKhau = BCrypt.Net.BCrypt.HashPassword(Password);
                existUser.GioiThieu = Introduce;
                existUser.Avatar = Avatar;
                existUser.TypeAccount = TypeAccount;
                existUser.CreateDate = milliseconds;

                db.SubmitChanges();

                return Json(new { code = 200, msg = "Chỉnh sửa tài khoản thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = "Lỗi: " + ex.Message });
            }
        }
        public JsonResult LockAccount(int id)
        {
            var finduser = db.USERs.Where(x => x.Id == id).SingleOrDefault();
            if(finduser == null)
            {
                return Json(new { code = 400, msg = "Không tồn tại!" });
            }
            finduser.IsDelete = !finduser.IsDelete;
            db.SubmitChanges();
            return Json(new { code = 200 });
        }
        public JsonResult DeleteAccount(int id)
        {
            var finduser = db.USERs.Where(x => x.Id == id).SingleOrDefault();
            if (finduser == null)
            {
                return Json(new { code = 400, msg = "Không tồn tại!" });
            }
            db.USERs.DeleteOnSubmit(finduser);
            db.SubmitChanges();
            return Json(new { code = 200 });
        }

    }
}