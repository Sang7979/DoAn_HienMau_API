using System;
using System.Collections.Generic;

namespace DoAn_HienMau_API.Models
{
    public class XuatKhoRequest
    {
        public DateTime NgayXuat { get; set; }
        public string MucDichXuat { get; set; } = "NoiBo";
        public int MaNhanVien { get; set; }
        public List<int> DsMaKho { get; set; } = new();
    }
}
