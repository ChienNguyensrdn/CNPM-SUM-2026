using CNPM.SUM._2026.Api.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace CNPM.SUM._2026.Tests.Controllers;

public class HealthControllerTests
{
    [Fact]
    public void Get_ReturnsOkWithHealthyPayload()
    {
        var controller = new HealthController();

        var result = controller.Get();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        var payload = okResult.Value;
        Assert.NotNull(payload);
        Assert.Contains("healthy", payload.ToString()!);
    }
}
