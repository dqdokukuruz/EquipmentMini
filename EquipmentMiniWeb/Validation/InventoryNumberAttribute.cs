using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace EquipmentMiniWeb.Validation
{
    public class InventoryNumberAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return false;
            }

            string number = value.ToString()!;

            return Regex.IsMatch(number, @"^INV-\d{3}$");
        }
    }
}