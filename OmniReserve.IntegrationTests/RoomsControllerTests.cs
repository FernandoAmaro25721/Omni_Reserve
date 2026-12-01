using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace OmniReserve.IntegrationTests;

public class RoomsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public RoomsControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetRooms_ReturnsOk()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/rooms");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetRoomById_WhenRoomDoesNotExist_ReturnsNotFound()
    {
        var client = _factory.CreateClient();
        var fakeId = Guid.NewGuid();

        var response = await client.GetAsync($"/api/rooms/{fakeId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateRoom_WithInvalidJson_ReturnsBadRequest()
    {
        var client = _factory.CreateClient();
        var badRequestPayload = new { RoomNumber = "", Type = 0, PricePerNight = -10 };
        var content = new StringContent(
            JsonSerializer.Serialize(badRequestPayload),
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/api/rooms", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}