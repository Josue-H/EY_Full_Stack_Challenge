using EY.Items.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EY.Items.Application.Interfaces
{
    public interface IItemService
    {
        Task<List<ItemDto>> GetAllAsync();
        Task<ItemDto?> GetByIdAsync(Guid id);
        Task<ItemDto> CreateAsync(ItemCreateDto dto, string? imageUrl = null);
        Task<ItemDto?> UpdateAsync(Guid id, ItemUpdateDto dto, string? imageUrl = null);
        Task<bool> DeleteAsync(Guid id);
    }
}
