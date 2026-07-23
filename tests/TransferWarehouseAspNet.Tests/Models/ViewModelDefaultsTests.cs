using TransferWarehouseAspNet.Models;

namespace TransferWarehouseAspNet.Tests.Models;

public class ViewModelDefaultsTests
{
    [Fact]
    public void TransferPageViewModel_InitializesEmptyCollections()
    {
        var model = new TransferPageViewModel();

        Assert.NotNull(model.Vehicles);
        Assert.Empty(model.Vehicles);
        Assert.NotNull(model.SendProducts);
        Assert.Empty(model.SendProducts);
        Assert.NotNull(model.ReceiveProducts);
        Assert.Empty(model.ReceiveProducts);
        Assert.NotNull(model.Logs);
        Assert.Empty(model.Logs);
        Assert.NotNull(model.CompareRows);
        Assert.Empty(model.CompareRows);
    }

    [Fact]
    public void TransferPageViewModel_InitializesCurrentTicket()
    {
        var model = new TransferPageViewModel();

        Assert.NotNull(model.CurrentTicket);
        Assert.Equal(string.Empty, model.CurrentTicket.Code);
        Assert.Equal(0, model.CurrentTicket.TotalSend);
        Assert.Equal(0, model.CurrentTicket.TotalReceive);
    }

    [Fact]
    public void VehicleViewModel_DefaultsToEmptyStrings()
    {
        var vehicle = new VehicleViewModel();

        Assert.Equal(string.Empty, vehicle.Code);
        Assert.Equal(string.Empty, vehicle.Name);
        Assert.Equal(string.Empty, vehicle.Type);
        Assert.Equal(string.Empty, vehicle.Keeper);
        Assert.Equal(string.Empty, vehicle.Status);
    }

    [Fact]
    public void ProductScanViewModel_DefaultsQtyToZero()
    {
        var scan = new ProductScanViewModel();

        Assert.Equal(0, scan.Qty);
        Assert.Equal(string.Empty, scan.Code);
        Assert.Equal(string.Empty, scan.Name);
        Assert.Equal(string.Empty, scan.User);
        Assert.Equal(string.Empty, scan.Time);
    }

    [Fact]
    public void TransferLogViewModel_DefaultsToEmptyStrings()
    {
        var log = new TransferLogViewModel();

        Assert.Equal(string.Empty, log.Time);
        Assert.Equal(string.Empty, log.User);
        Assert.Equal(string.Empty, log.Action);
    }
}
