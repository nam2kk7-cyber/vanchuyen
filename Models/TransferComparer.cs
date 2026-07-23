namespace TransferWarehouseAspNet.Models;

public static class TransferComparer
{
    public static Dictionary<string, int> SumQtyByCode(this IEnumerable<ProductScanViewModel> products) =>
        products
            .GroupBy(x => x.Code)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Qty));

    public static Dictionary<string, string> NamesByCode(this IEnumerable<ProductScanViewModel> products) =>
        products
            .GroupBy(x => x.Code)
            .ToDictionary(g => g.Key, g => g.First().Name);

    public static List<CompareRowViewModel> BuildCompareRows(
        IEnumerable<ProductScanViewModel> sendProducts,
        IEnumerable<ProductScanViewModel> receiveProducts)
    {
        var send = sendProducts.ToList();
        var receive = receiveProducts.ToList();

        var names = send.Concat(receive).NamesByCode();
        var sendMap = send.SumQtyByCode();
        var receiveMap = receive.SumQtyByCode();

        return sendMap.Keys
            .Union(receiveMap.Keys)
            .Select(code => new CompareRowViewModel
            {
                Code = code,
                Name = names.GetValueOrDefault(code, ""),
                SendQty = sendMap.GetValueOrDefault(code, 0),
                ReceiveQty = receiveMap.GetValueOrDefault(code, 0)
            })
            .ToList();
    }
}
