using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class BUS_Entry
    {
        private DAL_entry dal_Entry = new DAL_entry();

        public bool Add(PhieuNhap pn) => dal_Entry.Add(pn);
        public bool Delete(string maPhieuNhap) => dal_Entry.Delete(maPhieuNhap);
        public List<DTO_Entry> GetEntriesDateRange(DateTime fromDate, DateTime toDate) 
            => dal_Entry.GetEntriesDateRange(fromDate, toDate);
        public List<DTO_Entry> GetAll() => dal_Entry.GetAll();
        public List<DTO_Entry> SearchEntries(string keyword) => dal_Entry.SearchEntries(keyword);
    }
}
