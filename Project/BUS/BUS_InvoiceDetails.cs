using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class BUS_InvoiceDetails
    {
        DAL_invoiceDetails dal_invoiceDetails = new DAL_invoiceDetails();

        public bool Add(ChiTietHoaDon cthd) => dal_invoiceDetails.Add(cthd);
        public DTO_InvoiceDetails GetInvoiceDetails(string maHoaDon) => dal_invoiceDetails.GetInvoiceDetails(maHoaDon);
    }
}
