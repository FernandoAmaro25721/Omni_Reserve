using MediatR;
using OmniReserve.Domain.Entities;

namespace OmniReserve.Application.Rooms.Queries.GetAllRooms;

public record GetAllRoomsQuery() : IRequest<List<Room>>;