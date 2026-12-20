using Xunit;
using FixFlow.Models;
using FixFlow.Services;

namespace FixFlow.Tests;

public class PaymentServiceTests
{
    [Fact]
    public void GetJobTotal_UsesQuotedPartsWhenQuoteIsHigher_AndAddsLabour()
    {
        var job = new RepairJob
        {
            Estimate = new RepairEstimate { PartsAmount = 12_000m, LabourAmount = 5_000m },
            PartsUsed =
            [
                new JobPart { Quantity = 2, UnitPrice = 4_000m }
            ]
        };

        Assert.Equal(17_000m, PaymentService.GetJobTotal(job));
    }

    [Fact]
    public void GetJobTotal_UsesActualPartsWhenUsageExceedsQuote()
    {
        var job = new RepairJob
        {
            Estimate = new RepairEstimate { PartsAmount = 8_000m, LabourAmount = 3_000m },
            PartsUsed =
            [
                new JobPart { Quantity = 2, UnitPrice = 6_000m }
            ]
        };

        Assert.Equal(15_000m, PaymentService.GetJobTotal(job));
    }

    [Fact]
    public void GetJobTotal_WithoutEstimate_UsesRecordedPartsOnly()
    {
        var job = new RepairJob
        {
            PartsUsed =
            [
                new JobPart { Quantity = 3, UnitPrice = 250m }
            ]
        };

        Assert.Equal(750m, PaymentService.GetJobTotal(job));
    }
}
