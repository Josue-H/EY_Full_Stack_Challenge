using EY.Items.Application.Interfaces;
using EY.Items.Domain.Entities;
using EY.Items.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EY.Items.Infrastructure.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly AppDbContext _db;
        public ItemRepository(AppDbContext db) => _db = db;

        public async Task<List<Item>> GetAllAsync() =>
            await _db.Items.AsNoTracking().OrderByDescending(i => i.FechaCreacion).ToListAsync();

        public Task<Item?> GetByIdAsync(Guid id) =>
            _db.Items.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Item> AddAsync(Item entity)
        {
            _db.Items.Add(entity);
            await Task.CompletedTask;
            return entity;
        }

        public async Task UpdateAsync(Item entity)
        {
            _db.Items.Update(entity);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Item entity)
        {
            entity.IsDeleted = true;
            _db.Items.Update(entity);
            await Task.CompletedTask;

            // Actualmente se usa soft delete, pero si se quisiera hacer hard delete:
            //_db.Items.Remove(entity);
            //await Task.CompletedTask;
        }

        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
