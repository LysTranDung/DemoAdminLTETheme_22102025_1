using DemoAdminLTETheme.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DemoAdminLTETheme.Controllers
{
    public class QLSVController : Controller
    {
        // GET: QLSV
        public ActionResult DSSV()
        {
            return View();
        }

        public ActionResult ThemSV()
        {
            return View();
        }

        public ActionResult ChinhSua()
        {
            return View();
        }

        //public string Insert()
        //{
        //    string rs = "Test thử";

        //    return rs;
        //}

        public string Update()
        {
            string rs = ""; 
            string mssv_str = Request["txt_MSSV_hide"];

            DatabaseDataContext db = new DatabaseDataContext();

            //kiểm tra xem có đối tượng cần sửa hay không
            var sv_qr = db.tbl_SinhViens.Where(o => o.MSSV == mssv_str);
            if (sv_qr.Any())
            {
                //đúng là có đối tượng cần sửa
                string hoten_str = Request["txt_HoTen"];
                string gioitinh_str = Request["slc_GioiTinh"];
                string ngaysinh_str = Request["txt_NgaySinh"];
                string diachi_str = Request["txt_DiaChi"];
                string quequan_str = Request["txt_QueQuan"];

                switch (gioitinh_str)
                {
                    case "Nam":
                        gioitinh_str = "Nam";
                        break;
                    case "Nu":
                        gioitinh_str = "Nữ";
                        break;
                    case "Khac":
                        gioitinh_str = "Khác";
                        break;
                }

                //update thông tin cho đối tượng
                tbl_SinhVien sv_obj = sv_qr.SingleOrDefault();
                sv_obj.HoTen = hoten_str;
                var ngaysinh = new DateTime();
                var ngaysinh_arr = ngaysinh_str.Split('/');
                ngaysinh= DateTime.Parse(ngaysinh_arr[1] + "/" + ngaysinh_arr[0] + "/" + ngaysinh_arr[2]);
                sv_obj.NgaySinh = ngaysinh;
                sv_obj.GioiTinh = gioitinh_str;
                sv_obj.DiaChi = diachi_str;
                sv_obj.QueQuan = quequan_str;

                db.SubmitChanges();

                rs = "Cập nhật thông tin sinh viên thành công";
            }
            else
            {
                rs = "KHÔNG tồn tại đối tượng cần sửa";
            }


            

            return rs;
        }

        public string Lay_DSSV()
        {
            DatabaseDataContext db = new DatabaseDataContext();

            var dssv_qr = db.tbl_SinhViens.Where(o=> o.isDelete == null || o.isDelete == 0); //select * from tbl_sinhvien

            if (dssv_qr.Any()) //kiểm tra xem có bản ghi dữ liệu nào được trả về hay không?
            {
                //nếu có dữ liệu -> lấy dữ liệu và xử lý
                int sosv = dssv_qr.Count();

                //gửi dssv về cho view.
                //bằng cách convert dữ liệu ra dạng JSON.
                string rs = JsonConvert.SerializeObject(dssv_qr.ToList());
                
                return rs;
            }
            else
            {
                return "DSSV đang rỗng";
            }
        }

        public string LayTTSV()
        {
            string id_str = Request["id"];
            //string id = id_str.Substring(1, id_str.Length - 2);

            DatabaseDataContext db = new DatabaseDataContext();

            var dssv_qr = db.tbl_SinhViens.Where(o => o.MSSV == id_str); //select * from tbl_sinhvien where mssv=id

            if (dssv_qr.Any()) //kiểm tra xem có bản ghi dữ liệu nào được trả về hay không?
            {                
                //gửi thông tin sv về cho view.
                //bằng cách convert dữ liệu ra dạng JSON.
                string rs = JsonConvert.SerializeObject(dssv_qr.SingleOrDefault());

                return rs;
            }
            else
            {
                return "Không tìm thấy sv có MSSV=" +  id_str;
            }
        }

        public string Insert()
        {
            //lấy về mssv.
            string rs = "";
            string mssv_str = Request["txt_MSSV"];

            DatabaseDataContext db = new DatabaseDataContext();

            //kiểm tra xem đã tồn tại đối tượng sv có mssv này chưa
            var sv_qr = db.tbl_SinhViens.Where(o => o.MSSV == mssv_str);
            if (sv_qr.Any())
            {
                //Đã tồn tại sinh viên có mssv vừa nhập rồi. => thông báo tồn tại
                rs = "Đã tồn tại sinh viên có MSSV = " + mssv_str;
            }
            else
            {
                //chưa tồn tại sinh viên có mssv trên.
                string hoten_str = Request["txt_HoTen"];
                string gioitinh_str = Request["slc_GioiTinh"];
                string ngaysinh_str = Request["txt_NgaySinh"];
                string diachi_str = Request["txt_DiaChi"];
                string quequan_str = Request["txt_QueQuan"];

                switch (gioitinh_str)
                {
                    case "Nam":
                        gioitinh_str = "Nam";
                        break;
                    case "Nu":
                        gioitinh_str = "Nữ";
                        break;
                    case "Khac":
                        gioitinh_str = "Khác";
                        break;
                }

                //update thông tin cho đối tượng
                tbl_SinhVien sv_obj = new tbl_SinhVien();
                sv_obj.MSSV = mssv_str;
                sv_obj.HoTen = hoten_str;
                var ngaysinh = new DateTime();
                var ngaysinh_arr = ngaysinh_str.Split('/');
                ngaysinh = DateTime.Parse(ngaysinh_arr[1] + "/" + ngaysinh_arr[0] + "/" + ngaysinh_arr[2]);
                sv_obj.NgaySinh = ngaysinh;
                sv_obj.GioiTinh = gioitinh_str;
                sv_obj.DiaChi = diachi_str;
                sv_obj.QueQuan = quequan_str;

                try
                {
                    db.tbl_SinhViens.InsertOnSubmit(sv_obj);
                    db.SubmitChanges();
                    rs = "Thêm mới sinh viên thành công";

                }
                catch (Exception ex)
                {
                    rs = "Thêm mới sinh viên thất bại. Chi tiết lỗi: " + ex.Message;
                }
            }

            return rs;
        }

        //xóa mềm dữ liệu
        public string Delete()
        {
            string rs = "";
            string mssv_str = Request["id"];

            DatabaseDataContext db = new DatabaseDataContext();

            //kiểm tra xem có đối tượng cần xóa hay không
            var sv_qr = db.tbl_SinhViens.Where(o => o.MSSV == mssv_str);
            if (sv_qr.Any())
            {
                //đúng là có đối tượng cần xóa
                //update thông tin cho đối tượng
                tbl_SinhVien sv_obj = sv_qr.SingleOrDefault();
                sv_obj.isDelete = 1;
                sv_obj.Delete_at = DateTime.Now;
                //sv_obj.Delete_By = Session

                db.SubmitChanges();

                rs = "Xóa sinh viên thành công";
            }
            else
            {
                rs = "KHÔNG tồn tại đối tượng cần xóa";
            }

            return rs;
        }
    }
}