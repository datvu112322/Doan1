using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DAL
{
    public class DAL_productType
    {
        public List<LoaiSanPham> GetAll()
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    return db.LoaiSanPhams.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
    }
}
