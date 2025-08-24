using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace DAL
{
    public class DAL_serviceType
    {
        public List<LoaiDichVu> GetAll()
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    return db.LoaiDichVus.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
    }
}
