using Xunit;
using FixFlow.Models;
using FixFlow.Services;

namespace FixFlow.Tests;

public class JobWorkflowServiceTests
{
    [Fact]
    public void ReceivedJob_CanOnlyMoveToDiagnosingOrCancelled()
    {
        var service = new JobWorkflowService(null!);

        Assert.Equal(
            new[] { RepairJobStatus.Diagnosing, RepairJobStatus.Cancelled },
            service.GetAllowedNextStatuses(RepairJobStatus.Received)
        );
    }

    [Fact]
    public void ClosedJobs_HaveNoFurtherTransitions()
    {
        var service = new JobWorkflowService(null!);

        Assert.Empty(service.GetAllowedNextStatuses(RepairJobStatus.Collected));
        Assert.Empty(service.GetAllowedNextStatuses(RepairJobStatus.Cancelled));
    }
}
