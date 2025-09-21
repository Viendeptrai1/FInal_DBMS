using System;

namespace helloworld.DTOs
{
    /// <summary>
    /// Data Transfer Object cho bảng ton_kho
    /// </summary>
    public class TonKhoDTO
    {
        public int Id { get; set; }
        public int IdSp { get; set; }
        public string MaSp { get; set; } // Thông tin sản phẩm
        public string TenSp { get; set; }
        public string DonViTinh { get; set; }
        public int IdKho { get; set; }
        public string TenKho { get; set; } // Thông tin kho
        public int SoLuongTon { get; set; }
        public decimal GiaVon { get; set; }
        public decimal GiaTriTon { get; set; }

        public TonKhoDTO()
        {
            SoLuongTon = 0;
            GiaVon = 0;
            GiaTriTon = 0;
        }

        public TonKhoDTO(int id, int idSp, int idKho, int soLuongTon, decimal giaVon)
        {
            Id = id;
            IdSp = idSp;
            IdKho = idKho;
            SoLuongTon = soLuongTon;
            GiaVon = giaVon;
            GiaTriTon = soLuongTon * giaVon;
        }

        public void TinhGiaTriTon()
        {
            GiaTriTon = SoLuongTon * GiaVon;
        }

        public override string ToString()
        {
            return $"{MaSp} - {TenSp} tại {TenKho}: {SoLuongTon} {DonViTinh}";
        }
    }
}
