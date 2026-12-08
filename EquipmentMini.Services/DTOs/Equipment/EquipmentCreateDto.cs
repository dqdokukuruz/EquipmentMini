
namespace EquipmentMini.Services.DTOs.Equipment
{
    public class EquipmentCreateDto
    {
        public string Name { get; set; } = string.Empty;

        public string InventoryNumber { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public int RoomId { get; set; }

        public int ConditionId { get; set; }
    }
}
