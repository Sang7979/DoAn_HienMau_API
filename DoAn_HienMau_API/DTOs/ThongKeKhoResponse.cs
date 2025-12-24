using System;
using System.Collections.Generic;
using DoAn_HienMau_API.DTOs;

namespace DoAn_HienMau_API.Models
{
    public class ThongKeKhoResponse
    {
        public int TongNhapTui { get; set; }
        public double PhanTramNhapSoVoiTruoc { get; set; }

        public int TongXuatTui { get; set; }
        public double PhanTramXuatSoVoiTruoc { get; set; }

        public int TongMLTrongKho { get; set; }

        // % theo nhóm (tính theo ml trong kho hiện tại)
        public Dictionary<string, double> TiLeTheoNhom { get; set; } = new();

        public List<GiaoDichKhoDto> GiaoDichGanDay { get; set; } = new();
    }
}
