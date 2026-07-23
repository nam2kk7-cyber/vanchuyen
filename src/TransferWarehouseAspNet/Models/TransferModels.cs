namespace TransferWarehouseAspNet.Models;

public class VehicleViewModel
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string Keeper { get; set; } = "";
    public string Status { get; set; } = "";
}

public class ProductScanViewModel
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string User { get; set; } = "";
    public int Qty { get; set; }
    public string Time { get; set; } = "";
}

public class TransferLogViewModel
{
    public string Time { get; set; } = "";
    public string User { get; set; } = "";
    public string Action { get; set; } = "";
}

public class TransferTicketViewModel
{
    public string Code { get; set; } = "";
    public string FromWarehouse { get; set; } = "";
    public string ToWarehouse { get; set; } = "";
    public string VehicleCode { get; set; } = "";
    public string Status { get; set; } = "";
    public int TotalSend { get; set; }
    public int TotalReceive { get; set; }
}

public class CompareRowViewModel
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int SendQty { get; set; }
    public int ReceiveQty { get; set; }
    public int Diff => ReceiveQty - SendQty;
    public string Warning => Diff == 0 ? "Đủ" : "Lệch";
}

public class TransferPageViewModel
{
    public List<VehicleViewModel> Vehicles { get; set; } = new();
    public List<ProductScanViewModel> SendProducts { get; set; } = new();
    public List<ProductScanViewModel> ReceiveProducts { get; set; } = new();
    public List<TransferLogViewModel> Logs { get; set; } = new();
    public TransferTicketViewModel CurrentTicket { get; set; } = new();
    public List<CompareRowViewModel> CompareRows { get; set; } = new();
}
