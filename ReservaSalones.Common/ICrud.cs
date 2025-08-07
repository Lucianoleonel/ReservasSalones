using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReservaSalones.Application.Interfaces;

public interface ICrud<TDto, TKey>
{
    Task<IEnumerable<TDto>> GetAllAsync();
    Task<TDto?> GetByIdAsync(TKey id);
    Task<(bool IsSuccess, TDto? Value, string? Error)> CreateAsync(TDto dto);
    Task<(bool IsSuccess, TDto? Value, string? Error)> UpdateAsync(TDto dto);
    Task<bool> DeleteAsync(TKey id);
}