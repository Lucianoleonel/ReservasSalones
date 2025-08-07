using ReservaSalones.Application.DTOs;
using ReservaSalones.Application.Validation;

namespace ReservaSalones.Tests;


public class SalonValidatorTests
{
    const string ErrorSalonNoSeleccionado = "Debe seleccionar un salón.";
        
    [Fact]
    public async Task Salon_No_Seleccionado()
    {
        var validator = new ClienteValidator();
        var dto = new ReservaCreateDto
        {
            SalonId = 0, // Salon no seleccionado
        };

        var (isValid, error) = await validator.ValidateAsync(dto);

        Assert.False(isValid);
        Assert.Equal(ErrorSalonNoSeleccionado, error);
    }

    [Fact]
    public async Task Salon_Seleccionado()
    {
        var validator = new SalonValidator();
        var dto = new ReservaCreateDto
        {
            SalonId = 1, // Salon no seleccionado
        };

        var (isValid, error) = await validator.ValidateAsync(dto);

        Assert.True(isValid);
        Assert.Equal(string.Empty, error);
    }

}