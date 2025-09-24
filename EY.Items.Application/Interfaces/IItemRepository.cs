using EY.Items.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EY.Items.Application.Interfaces
{
    public interface IItemRepository
    {
        Task<List<Item>> GetAllAsync();
        Task<Item?> GetByIdAsync(Guid id);
        Task<Item> AddAsync(Item entity);
        Task UpdateAsync(Item entity);
        Task DeleteAsync(Item entity);
        Task SaveChangesAsync();
    }
}
