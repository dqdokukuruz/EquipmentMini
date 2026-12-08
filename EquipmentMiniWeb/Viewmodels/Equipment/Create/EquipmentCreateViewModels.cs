using System.ComponentModel.DataAnnotations;
using EquipmentMiniWeb.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EquipmentMini.Web.ViewModels.Equipment.Create
{
    public class EquipmentCreateViewModel
    {
        [Required(ErrorMessage = "Въведи име.")]
        [StringLength(100)]
        [Display(Name = "Име")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Въведи инвентарен номер.")]
        [StringLength(30)]
        [Display(Name = "Инвентарен номер")]
        [InventoryNumber(ErrorMessage = "Форматът трябва да бъде INV-001.")]
        public string InventoryNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Избери категория.")]
        [Display(Name = "Категория")]
        public int CategoryId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Избери стая.")]
        [Display(Name = "Стая")]
        public int RoomId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Избери състояние.")]
        [Display(Name = "Състояние")]
        public int ConditionId { get; set; }


        public IEnumerable<SelectListItem> Categories { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Rooms { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Conditions { get; set; }
            = new List<SelectListItem>();


    }
}