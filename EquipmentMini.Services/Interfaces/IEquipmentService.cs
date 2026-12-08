
using EquipmentMini.Entities;
using EquipmentMini.Services.DTOs.Equipment;

namespace EquipmentMini.Services.Interfaces
{
    public interface IEquipmentService
    {
        Task<List<EquipmentListDto>> GetAllAsync(string? searchString);

        Task<Equipment?> GetByIdAsync(int id);

        Task CreateAsync(Equipment equipment);

        Task<bool> InventoryNumberExistsAsync(string inventoryNumber);

        Task UpdateAsync(Equipment equipment);

        Task DeleteAsync(int id);

        Task CreateAsync(EquipmentCreateDto equipmentDto);

        Task<List<Category>> GetCategoriesAsync();

        Task<List<Room>> GetRoomsAsync();

        Task<List<Condition>> GetConditionsAsync();
    }
}
