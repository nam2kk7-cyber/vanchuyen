using Microsoft.AspNetCore.Mvc;
using TransferWarehouseAspNet.Controllers;
using TransferWarehouseAspNet.Models;

namespace TransferWarehouseAspNet.Tests.Controllers;

public class HomeControllerTests
{
    private static TransferPageViewModel GetModel()
    {
        var controller = new HomeController();
        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        return Assert.IsType<TransferPageViewModel>(viewResult.Model);
    }

    [Fact]
    public void Index_ReturnsViewResultWithTransferPageViewModel()
    {
        var model = GetModel();

        Assert.NotNull(model);
    }

    [Fact]
    public void Index_PopulatesAllSections()
    {
        var model = GetModel();

        Assert.NotEmpty(model.Vehicles);
        Assert.NotEmpty(model.SendProducts);
        Assert.NotEmpty(model.ReceiveProducts);
        Assert.NotEmpty(model.Logs);
        Assert.NotEmpty(model.CompareRows);
        Assert.NotNull(model.CurrentTicket);
    }

    [Fact]
    public void Index_TotalSend_EqualsSumOfSendQuantities()
    {
        var model = GetModel();

        var expected = model.SendProducts.Sum(p => p.Qty);

        Assert.Equal(expected, model.CurrentTicket.TotalSend);
        // 15 + 7 + 50 + 20
        Assert.Equal(92, model.CurrentTicket.TotalSend);
    }

    [Fact]
    public void Index_TotalReceive_EqualsSumOfReceiveQuantities()
    {
        var model = GetModel();

        var expected = model.ReceiveProducts.Sum(p => p.Qty);

        Assert.Equal(expected, model.CurrentTicket.TotalReceive);
        // 22 + 45 + 25
        Assert.Equal(92, model.CurrentTicket.TotalReceive);
    }

    [Fact]
    public void Index_CompareRows_HaveOneEntryPerDistinctProductCode()
    {
        var model = GetModel();

        var distinctCodes = model.SendProducts
            .Select(p => p.Code)
            .Union(model.ReceiveProducts.Select(p => p.Code))
            .ToList();

        Assert.Equal(distinctCodes.Count, model.CompareRows.Count);
        Assert.Equal(model.CompareRows.Select(r => r.Code).Distinct().Count(), model.CompareRows.Count);
    }

    [Fact]
    public void Index_CompareRows_AggregateDuplicateSendScans()
    {
        var model = GetModel();

        // SP001 is scanned twice on send side (15 + 7 = 22).
        var sp001 = model.CompareRows.Single(r => r.Code == "SP001");

        Assert.Equal(22, sp001.SendQty);
        Assert.Equal(22, sp001.ReceiveQty);
        Assert.Equal(0, sp001.Diff);
        Assert.Equal("Đủ", sp001.Warning);
    }

    [Fact]
    public void Index_CompareRows_DetectShortages()
    {
        var model = GetModel();

        // SP002: sent 50, received 45 -> short by 5.
        var sp002 = model.CompareRows.Single(r => r.Code == "SP002");
        Assert.Equal(50, sp002.SendQty);
        Assert.Equal(45, sp002.ReceiveQty);
        Assert.Equal(-5, sp002.Diff);
        Assert.Equal("Lệch", sp002.Warning);

        // SP003: sent 20, received 25 -> surplus of 5.
        var sp003 = model.CompareRows.Single(r => r.Code == "SP003");
        Assert.Equal(20, sp003.SendQty);
        Assert.Equal(25, sp003.ReceiveQty);
        Assert.Equal(5, sp003.Diff);
        Assert.Equal("Lệch", sp003.Warning);
    }

    [Fact]
    public void Index_CompareRows_ResolveProductNames()
    {
        var model = GetModel();

        Assert.All(model.CompareRows, row => Assert.False(string.IsNullOrEmpty(row.Name)));
        Assert.Equal("Camera IP 2MP", model.CompareRows.Single(r => r.Code == "SP001").Name);
    }

    [Fact]
    public void Index_SumOfCompareSendQty_MatchesTicketTotalSend()
    {
        var model = GetModel();

        Assert.Equal(model.CurrentTicket.TotalSend, model.CompareRows.Sum(r => r.SendQty));
        Assert.Equal(model.CurrentTicket.TotalReceive, model.CompareRows.Sum(r => r.ReceiveQty));
    }
}
