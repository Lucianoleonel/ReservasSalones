using ReservaSalones.Application.DTOs;
using ReservaSalones.Application.Validation;

namespace ReservaSalones.Tests;


public class ClienteValidatorTests
{
    const string ErrorClienteNoSeleccionado = "Debe seleccionar un cliente.";
    const string ErrorSalonNoSeleccionado = "Debe seleccionar un salón.";
    [Fact]
    public async Task Cliente_No_Seleccionado()
    {
        var validator = new ClienteValidator();
        var dto = new ReservaCreateDto
        {
            IdCliente = 0, // Cliente no seleccionado
        };

        var (isValid, error) = await validator.ValidateAsync(dto);

        Assert.False(isValid);
        Assert.Equal(ErrorClienteNoSeleccionado, error);
    }

    [Fact]
    public async Task Cliente_Seleccionado()
    {
        var validator = new SalonValidator();
        var dto = new ReservaCreateDto
        {
            IdCliente = 1,
        };

        var (isValid, error) = await validator.ValidateAsync(dto);

        Assert.True(isValid);
        Assert.Equal(string.Empty, error);
    }

}