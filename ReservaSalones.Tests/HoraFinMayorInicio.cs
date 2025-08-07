using ReservaSalones.Application.DTOs;
using ReservaSalones.Application.Validation;

namespace ReservaSalones.Tests;


public class HoraFinMayorInicioTests
{   

    [Fact]
    public async Task ValidateAsync_HoraFinMenorOIgualQueInicio_RetornaError()
    {
        var validator = new HoraFinMayorInicioValidator();
        var dto = new ReservaCreateDto
        {
            HoraInicio = TimeSpan.FromHours(12),
            HoraFin = TimeSpan.FromHours(11)
        };

        var (isValid, error) = await validator.ValidateAsync(dto);

        Assert.False(isValid);
        Assert.Equal("La hora de fin debe ser mayor a la de inicio", error);
    }

    [Fact]
    public async Task ValidateAsync_HorarioCorrecto_RetornaValido()
    {
        var validator = new HorarioValidator();
        var dto = new ReservaCreateDto
        {
            HoraInicio = TimeSpan.FromHours(10),
            HoraFin = TimeSpan.FromHours(12)
        };

        var (isValid, error) = await validator.ValidateAsync(dto);

        Assert.True(isValid);
        Assert.Null(error);
    }

}