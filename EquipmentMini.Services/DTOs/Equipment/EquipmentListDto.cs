namespace EquipmentMini.Services.DTOs.Equipment
{
    public class EquipmentListDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string InventoryNumber { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string RoomName { get; set; } = string.Empty;

        public string ConditionName { get; set; } = string.Empty;
    }
}
