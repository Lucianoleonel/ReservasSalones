using Moq;
using ReservaSalones.Application.DTOs;
using ReservaSalones.Application.Validation;
using ReservaSalones.Domain.Entities;
using ReservaSalones.Infrastructure.Interfaces;

namespace ReservaSalones.Tests;

public class SuperposicionValidatorTests
{
    [Fact]
    public async Task ValidateAsync_ReservaSuperpuesta_RetornaError()
    {
        var mockRepo = new Mock<IReservaRepository>();
        mockRepo.Setup(r => r.GetReservasPorFechaSalonAsync(It.IsAny<DateTime>(), It.IsAny<int>()))
            .ReturnsAsync(new List<Reserva>
            {
                new Reserva
                {
                    HoraInicio = TimeSpan.FromHours(10),
                    HoraFin = TimeSpan.FromHours(12)
                }
            });

        var validator = new SuperposicionValidator(mockRepo.Object);
        var dto = new ReservaCreateDto
        {
            Fecha = DateTime.Today,
            SalonId = 1,
            HoraInicio = TimeSpan.FromHours(11),
            HoraFin = TimeSpan.FromHours(13)
        };

        var (isValid, error) = await validator.ValidateAsync(dto);

        Assert.False(isValid);
        Assert.Equal("Conflicto de horario o no hay 30 minutos de acondicionamiento", error);
    }

    [Fact]
    public async Task ValidateAsync_ReservaSinSuperposicion_RetornaValido()
    {
        var mockRepo = new Mock<IReservaRepository>();
        mockRepo.Setup(r => r.GetReservasPorFechaSalonAsync(It.IsAny<DateTime>(), It.IsAny<int>()))
            .ReturnsAsync(new List<Reserva>
            {
                new Reserva
                {
                    HoraInicio = TimeSpan.FromHours(10),
                    HoraFin = TimeSpan.FromHours(12)
                }
            });

        var validator = new SuperposicionValidator(mockRepo.Object);
        var dto = new ReservaCreateDto
        {
            Fecha = DateTime.Today,
            SalonId = 1,
            HoraInicio = TimeSpan.FromHours(12).Add(TimeSpan.FromMinutes(30)),
            HoraFin = TimeSpan.FromHours(14)
        };

        var (isValid, error) = await validator.ValidateAsync(dto);

        Assert.True(isValid);
        Assert.Null(error);
    }
}
