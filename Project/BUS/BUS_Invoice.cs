using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class BUS_Invoice
    {
        DAL_invoice dal_invoice = new DAL_invoice();
        public bool Add(HoaDon hd) => dal_invoice.Add(hd);
        public bool Delete(string maHoaDon) => dal_invoice.Delete(maHoaDon);
        public List<DTO_Invoice> GetAll() => dal_invoice.GetAll();
        public List<DTO_Invoice> GetInvoicesByDateRange(DateTime fromDate, DateTime toDate) 
            => dal_invoice.GetInvoicesByDateRange(fromDate, toDate);  
        public List<DTO_Invoice> SearchInvoices(string keyword) => dal_invoice.SearchInvoices(keyword);
    }
}
