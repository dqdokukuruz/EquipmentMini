
using EquipmentMini.Services.DTOs.Equipment;

namespace EquipmentMini.Web.ViewModels.Equipment
{
    public class EquipmentIndexViewModel
    {
        public IEnumerable<EquipmentListDto> Equipment { get; set; }
            = new List<EquipmentListDto>();
    }
}
