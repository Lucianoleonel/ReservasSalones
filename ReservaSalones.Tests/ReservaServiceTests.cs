using Moq;
using ReservaSalones.Application.DTOs;
using ReservaSalones.Application.Validation;
using ReservaSalones.Infrastructure.Repositories;

public class ReservaServiceTests
{
    [Fact]
    public async Task CrearReservaAsync_HoraFinMenorQueInicio_RetornaError()
    {
        var repoMock = new Mock<ReservaRepository>(null!);
        var validators = new List<IReservaValidator> { new HorarioValidator() };

        var service = new ReservaService(repoMock.Object, validators);

        var dto = new ReservaCreateDto
        {
            SalonId = 1,
            Fecha = DateTime.Today,
            HoraInicio = TimeSpan.FromHours(12),
            HoraFin = TimeSpan.FromHours(11),
            NombreCliente = "Test"
        };

        var result = await service.CrearReservaAsync(dto);

        Assert.False(result.IsSuccess);
        Assert.Equal("La hora de fin debe ser mayor a la de inicio", result.Error);
    }
}
