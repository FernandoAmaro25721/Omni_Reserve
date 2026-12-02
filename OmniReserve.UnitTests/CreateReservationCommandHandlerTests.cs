using NSubstitute;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Application.Reservations.Commands.CreateReservation;
using OmniReserve.Domain.Entities;
using Xunit;

namespace OmniReserve.UnitTests;

public class CreateReservationCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenValidCommand_ReturnsNewReservationIdAndSaves()
    {
        // 1. Arrange
        var reservationRepoMock = Substitute.For<IReservationRepository>();

        var command = new CreateReservationCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            250.00m);

        // Stub: simular que la habitación SÍ está disponible
        reservationRepoMock
            .IsRoomAvailableAsync(command.RoomId, command.StartDate, command.EndDate)
            .Returns(true);

        // Si tu handler recibe más dependencias en su constructor, agrega sus mocks con Substitute.For<...>
        var handler = new CreateReservationCommandHandler(reservationRepoMock);

        // 2. Act
        var resultId = await handler.Handle(command, CancellationToken.None);

        // 3. Assert
        Assert.NotEqual(Guid.Empty, resultId);
        await reservationRepoMock.Received(1).AddAsync(Arg.Any<Reservation>());
    }

    [Fact]
    public async Task Handle_WhenRoomIsNotAvailable_ThrowsException()
    {
        // 1. Arrange
        var reservationRepoMock = Substitute.For<IReservationRepository>();

        var command = new CreateReservationCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            250.00m);

        // Stub crítico: simular que la habitación NO está disponible en esas fechas
        reservationRepoMock
            .IsRoomAvailableAsync(command.RoomId, command.StartDate, command.EndDate)
            .Returns(false);

        // Si tu handler recibe más mocks en el constructor, agrégalos aquí
        var handler = new CreateReservationCommandHandler(reservationRepoMock);

        // 2. Act & Assert
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Ajusta el tipo de excepción si tu handler lanza una excepción específica (ej. InvalidOperationException)
        await Assert.ThrowsAsync<Exception>(act);

        // 3. Aserción negativa: nunca se debe intentar guardar la reserva
        await reservationRepoMock.DidNotReceive().AddAsync(Arg.Any<Reservation>());
    }
}