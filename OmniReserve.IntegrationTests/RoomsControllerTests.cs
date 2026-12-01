using System.Net;
using System.Text;
using System.Text.Json;
using Xunit;

namespace OmniReserve.IntegrationTests;

public class RoomsControllerTests : IClassFixture<OmniReserveWebApplicationFactory>
{
    private readonly OmniReserveWebApplicationFactory _factory;

    public RoomsControllerTests(OmniReserveWebApplicationFactory factory)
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

    [Fact]
    public async Task CreateRoom_ReturnsCreatedResponse()
    {
        var client = _factory.CreateClient();

        var newRoom = new
        {
            RoomNumber = "999",
            Type = 2,
            PricePerNight = 500m
        };

        var content = new StringContent(
            JsonSerializer.Serialize(newRoom),
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/api/rooms", content);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
    }
}