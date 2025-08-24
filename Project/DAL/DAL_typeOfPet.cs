using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class DAL_typeOfPet
    {
        public List<LoaiThuCung> GetAll()
        {
            try
            {
                using(QLThuCungEntities1 db = new QLThuCungEntities1())
                {
                    return db.LoaiThuCungs.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
        public string GetNameByID(string maLoai)
        {
            try
            {
                using(QLThuCungEntities1 db = new QLThuCungEntities1())
                {
                    var loai = db.LoaiThuCungs.FirstOrDefault(l => l.MaLoaiThuCung == maLoai);
                    return loai != null ? loai.TenLoai : "";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }

    }
}
