
using EquipmentMini.Contexts;
using EquipmentMini.Entities;
using EquipmentMini.Services.DTOs.Equipment;
using EquipmentMini.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EquipmentMini.Services.Services
{
    public class EquipmentService : IEquipmentService
    {
        private readonly EquipmentDbContext _context;

        public EquipmentService(EquipmentDbContext context)
        {
            _context = context;
        }

        public async Task<List<EquipmentListDto>> GetAllAsync(string? searchString)
        {
            IQueryable<Equipment> equipment = _context.Equipment;

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                equipment = equipment.Where(e =>
                    e.Name.Contains(searchString) ||
                    e.InventoryNumber.Contains(searchString) ||
                    e.Category.Name.Contains(searchString) ||
                    e.Room.Name.Contains(searchString) ||
                    e.Condition.Name.Contains(searchString));
            }

            return await equipment
                .Select(e => new EquipmentListDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    InventoryNumber = e.InventoryNumber,
                    CategoryName = e.Category.Name,
                    RoomName = e.Room.Name,
                    ConditionName = e.Condition.Name
                })
                .ToListAsync();
        }

        public async Task<Equipment?> GetByIdAsync(int id)
        {
            return await _context.Equipment.FindAsync(id);
        }

        public async Task CreateAsync(Equipment equipment)
        {
            _context.Equipment.Add(equipment);
            await _context.SaveChangesAsync();
        }

        public async Task CreateAsync(EquipmentCreateDto equipmentDto)
        {
            var equipment = new Equipment
            {
                Name = equipmentDto.Name,
                InventoryNumber = equipmentDto.InventoryNumber,
                CategoryId = equipmentDto.CategoryId,
                RoomId = equipmentDto.RoomId,
                ConditionId = equipmentDto.ConditionId
            };

            _context.Equipment.Add(equipment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Equipment equipment)
        {
            _context.Equipment.Update(equipment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var equipment = await _context.Equipment.FindAsync(id);

            if (equipment != null)
            {
                _context.Equipment.Remove(equipment);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> InventoryNumberExistsAsync(string inventoryNumber)
        {
            return await _context.Equipment.AnyAsync(e => e.InventoryNumber == inventoryNumber);
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<List<Room>> GetRoomsAsync()
        {
            return await _context.Rooms.ToListAsync();
        }

        public async Task<List<Condition>> GetConditionsAsync()
        {
            return await _context.Conditions.ToListAsync();
        }
    }
}
