using EY.Items.Application.DTOs;
using EY.Items.Application.Interfaces;
using EY.Items.Domain.Entities;

namespace EY.Items.Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _repo;

        public ItemService(IItemRepository repo) => _repo = repo;

        public async Task<List<ItemDto>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            return items.Select(MapToDto).ToList();
        }

        public async Task<ItemDto?> GetByIdAsync(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            return item is null ? null : MapToDto(item);
        }

        public async Task<ItemDto> CreateAsync(ItemCreateDto dto, string? imageUrl = null)
        {
            var entity = new Item
            {
                Id = Guid.NewGuid(),
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Precio = dto.Precio,
                FechaCreacion = DateTime.UtcNow,
                ImagenUrl = imageUrl
            };

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            return MapToDto(entity);
        }

        public async Task<ItemDto?> UpdateAsync(Guid id, ItemUpdateDto dto, string? imageUrl = null)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity is null) return null;

            entity.Nombre = dto.Nombre;
            entity.Descripcion = dto.Descripcion;
            entity.Precio = dto.Precio;

            if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                entity.ImagenUrl = imageUrl;
            }

            await _repo.UpdateAsync(entity);
            await _repo.SaveChangesAsync();

            return MapToDto(entity);
        }


        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity is null) return false;

            await _repo.DeleteAsync(entity);
            await _repo.SaveChangesAsync();
            return true;
        }

        private static ItemDto MapToDto(Item i) => new()
        {
            Id = i.Id,
            Nombre = i.Nombre,
            Descripcion = i.Descripcion,
            Precio = i.Precio,
            FechaCreacion = i.FechaCreacion,
            ImagenUrl = i.ImagenUrl
        };
    }
}
