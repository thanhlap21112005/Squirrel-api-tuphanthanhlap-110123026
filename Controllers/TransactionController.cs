using Microsoft.AspNetCore.Mvc;
using SquirrelApiTuPhanThanhLap110123026.Models;

namespace SquirrelApiTuPhanThanhLap110123026.Controllers;

[ApiController]
[Route("api/giaodich")]
public class TransactionController : ControllerBase
{
    private static readonly List<Transaction> Transactions = new()
    {
        new Transaction
        {
            Id = 1,
            SoTaiKhoan = "1023456789",
            SoTien = 500000,
            LoaiGiaoDich = "Nạp tiền"
        },
        new Transaction
        {
            Id = 2,
            SoTaiKhoan = "1023456789",
            SoTien = 200000,
            LoaiGiaoDich = "Rút tiền"
        },
        new Transaction
        {
            Id = 3,
            SoTaiKhoan = "1098765432",
            SoTien = 1000000,
            LoaiGiaoDich = "Nạp tiền"
        },
        new Transaction
        {
            Id = 4,
            SoTaiKhoan = "1098765432",
            SoTien = 150000,
            LoaiGiaoDich = "Rút tiền"
        },
        new Transaction
        {
            Id = 5,
            SoTaiKhoan = "1055566677",
            SoTien = 300000,
            LoaiGiaoDich = "Nạp tiền"
        }
    };

    [HttpGet]
    public ActionResult<IEnumerable<Transaction>> GetNapTien()
    {
        var result = Transactions
            .Where(t => t.LoaiGiaoDich == "Nạp tiền")
            .ToList();

        return Ok(result);
    }
}
