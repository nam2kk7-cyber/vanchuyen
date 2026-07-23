using Microsoft.AspNetCore.Mvc;
using TransferWarehouseAspNet.Models;

namespace TransferWarehouseAspNet.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var sendProducts = new List<ProductScanViewModel>
        {
            new() { Code = "SP001", Name = "Camera IP 2MP", User = "Nguyễn A", Qty = 15, Time = "08:35 13/05/2026" },
            new() { Code = "SP001", Name = "Camera IP 2MP", User = "Trần B", Qty = 7, Time = "08:42 13/05/2026" },
            new() { Code = "SP002", Name = "Đầu ghi NVR 8 kênh", User = "Nguyễn A", Qty = 50, Time = "09:05 13/05/2026" },
            new() { Code = "SP003", Name = "Ổ cứng 1TB", User = "Lê C", Qty = 20, Time = "09:12 13/05/2026" }
        };

        var receiveProducts = new List<ProductScanViewModel>
        {
            new() { Code = "SP001", Name = "Camera IP 2MP", User = "Kho B - Minh", Qty = 22, Time = "13:05 13/05/2026" },
            new() { Code = "SP002", Name = "Đầu ghi NVR 8 kênh", User = "Kho B - Hòa", Qty = 45, Time = "13:12 13/05/2026" },
            new() { Code = "SP003", Name = "Ổ cứng 1TB", User = "Kho B - Minh", Qty = 25, Time = "13:18 13/05/2026" }
        };

        var productNames = sendProducts
            .Concat(receiveProducts)
            .GroupBy(x => x.Code)
            .ToDictionary(g => g.Key, g => g.First().Name);

        var sendMap = sendProducts
            .GroupBy(x => x.Code)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Qty));

        var receiveMap = receiveProducts
            .GroupBy(x => x.Code)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Qty));

        var productCodes = sendMap.Keys.Union(receiveMap.Keys);

        var model = new TransferPageViewModel
        {
            Vehicles = new List<VehicleViewModel>
            {
                new() { Code = "XEOTO001", Name = "Xe tải Hà Nội 29C-88888", Type = "Ô tô nội bộ", Keeper = "Nguyễn Văn A", Status = "Hoạt động" },
                new() { Code = "XEMAY002", Name = "Xe máy giao nhanh", Type = "Xe máy nội bộ", Keeper = "Trần Văn B", Status = "Hoạt động" },
                new() { Code = "GHN001", Name = "Giao hàng nhanh", Type = "Đối tác chuyển phát", Keeper = "GHN", Status = "Hoạt động" }
            },
            SendProducts = sendProducts,
            ReceiveProducts = receiveProducts,
            Logs = new List<TransferLogViewModel>
            {
                new() { Time = "08:20", User = "Admin", Action = "Tạo phiếu VC000123" },
                new() { Time = "08:35", User = "Nguyễn A", Action = "Bắn SP001 số lượng 15" },
                new() { Time = "09:30", User = "Quản lý Kho A", Action = "Ký xe lăn bánh" },
                new() { Time = "13:05", User = "Kho B - Minh", Action = "Nhận SP001 số lượng 22" },
                new() { Time = "13:30", User = "Quản lý Kho B", Action = "Phát hiện chênh lệch SP002, SP003" }
            },
            CurrentTicket = new TransferTicketViewModel
            {
                Code = "VC000123",
                FromWarehouse = "Kho A",
                ToWarehouse = "Kho B",
                VehicleCode = "XEOTO001",
                Status = "Có chênh lệch",
                TotalSend = sendProducts.Sum(x => x.Qty),
                TotalReceive = receiveProducts.Sum(x => x.Qty)
            },
            CompareRows = productCodes.Select(code => new CompareRowViewModel
            {
                Code = code,
                Name = productNames.GetValueOrDefault(code, ""),
                SendQty = sendMap.GetValueOrDefault(code, 0),
                ReceiveQty = receiveMap.GetValueOrDefault(code, 0)
            }).ToList()
        };

        return View(model);
    }
}
