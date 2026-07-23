using TransferWarehouseAspNet.Models;

namespace TransferWarehouseAspNet.Tests.Models;

public class CompareRowViewModelTests
{
    [Fact]
    public void Diff_IsReceiveMinusSend_WhenReceiveGreater()
    {
        var row = new CompareRowViewModel { SendQty = 15, ReceiveQty = 22 };

        Assert.Equal(7, row.Diff);
    }

    [Fact]
    public void Diff_IsNegative_WhenReceiveLessThanSend()
    {
        var row = new CompareRowViewModel { SendQty = 50, ReceiveQty = 45 };

        Assert.Equal(-5, row.Diff);
    }

    [Fact]
    public void Diff_IsZero_WhenQuantitiesMatch()
    {
        var row = new CompareRowViewModel { SendQty = 20, ReceiveQty = 20 };

        Assert.Equal(0, row.Diff);
    }

    [Fact]
    public void Warning_IsDu_WhenQuantitiesMatch()
    {
        var row = new CompareRowViewModel { SendQty = 10, ReceiveQty = 10 };

        Assert.Equal("Đủ", row.Warning);
    }

    [Theory]
    [InlineData(10, 12)]
    [InlineData(12, 10)]
    [InlineData(0, 5)]
    [InlineData(5, 0)]
    public void Warning_IsLech_WhenQuantitiesDiffer(int send, int receive)
    {
        var row = new CompareRowViewModel { SendQty = send, ReceiveQty = receive };

        Assert.Equal("Lệch", row.Warning);
    }

    [Fact]
    public void Warning_IsDu_ForDefaultZeroQuantities()
    {
        var row = new CompareRowViewModel();

        Assert.Equal(0, row.Diff);
        Assert.Equal("Đủ", row.Warning);
    }

    [Fact]
    public void Diff_ReflectsUpdatedQuantities()
    {
        var row = new CompareRowViewModel { SendQty = 5, ReceiveQty = 5 };
        Assert.Equal("Đủ", row.Warning);

        row.ReceiveQty = 8;

        Assert.Equal(3, row.Diff);
        Assert.Equal("Lệch", row.Warning);
    }
}
