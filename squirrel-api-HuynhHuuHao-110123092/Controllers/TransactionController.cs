using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace squirrel_api_HuynhHuuHao_110123092.Controllers
{
    [ApiController]
    [Route("api/giaodich")]
    public class TransactionController : ControllerBase
    {
        // Khởi tạo cứng danh sách 5 dòng dữ liệu mẫu theo đề bài
        private static readonly List<Transaction> _transactions = new List<Transaction>
        {
            new Transaction { Id = 1, SoTaiKhoan = "1023456789", SoTien = 500000, LoaiGiaoDich = "Nap tien" },
            new Transaction { Id = 2, SoTaiKhoan = "1023456789", SoTien = 200000, LoaiGiaoDich = "Rut tien" },
            new Transaction { Id = 3, SoTaiKhoan = "1098765432", SoTien = 1000000, LoaiGiaoDich = "Nap tien" },
            new Transaction { Id = 4, SoTaiKhoan = "1098765432", SoTien = 15000, LoaiGiaoDich = "Rut tien" },
            new Transaction { Id = 5, SoTaiKhoan = "1055566677", SoTien = 300000, LoaiGiaoDich = "Nap tien" }
        };

        [HttpGet]
        public IActionResult GetNapTien()
        {
            // Lọc ra các giao dịch có loại là "Nap tien"
            var result = _transactions.Where(t => t.LoaiGiaoDich == "Nap tien").ToList();
            return Ok(result);
        }
    }
}