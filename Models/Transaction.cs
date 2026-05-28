namespace SquirrelApiTuPhanThanhLap110123026.Models;

public class Transaction
{
    public int Id { get; set; }

    public string SoTaiKhoan { get; set; } = string.Empty;

    public decimal SoTien { get; set; }

    public string LoaiGiaoDich { get; set; } = string.Empty;
}
