using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class BUS_EntryDetails
    {
        private DAL_entryDetails dal_EntryDetails = new DAL_entryDetails();

        public bool Add(ChiTietPhieuNhap ct) => dal_EntryDetails.Add(ct);

        public DTO_EntryDetails GetEntryDetails(string maPhieuNhap) => dal_EntryDetails.GetEntryDetails(maPhieuNhap);
    }
}
