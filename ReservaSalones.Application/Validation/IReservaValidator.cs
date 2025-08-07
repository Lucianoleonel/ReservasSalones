using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReservaSalones.Application.DTOs;

namespace ReservaSalones.Application.Validation
{   

    public interface IReservaValidator
    {
        Task<(bool IsValid, string? Error)> ValidateAsync(ReservaCreateDto dto);
    }
}
