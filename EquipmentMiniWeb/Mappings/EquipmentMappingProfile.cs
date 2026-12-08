
using AutoMapper;
using EquipmentMini.Web.ViewModels.Equipment.Create;
using EquipmentMini.Services.DTOs.Equipment;

namespace EquipmentMiniWeb.Mappings
{
    public class EquipmentMappingProfile : Profile
    {
        public EquipmentMappingProfile()
        {
            CreateMap<EquipmentCreateViewModel, EquipmentCreateDto>();
        }
    }
}
