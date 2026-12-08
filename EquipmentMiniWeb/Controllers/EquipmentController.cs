using Microsoft.AspNetCore.Mvc.Rendering;

using EquipmentMini.Web.ViewModels.Equipment;
using EquipmentMini.Entities;
using EquipmentMini.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using EquipmentMini.Web.ViewModels.Equipment.Create;
using EquipmentMini.Services.DTOs.Equipment;



namespace EquipmentMiniWeb.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly IEquipmentService _equipmentService;

        private readonly IMapper _mapper;

        public EquipmentController(IEquipmentService equipmentService,IMapper mapper)
        {
            _equipmentService = equipmentService;
            _mapper = mapper;
        }

        private async Task PopulateDropdowns(EquipmentCreateViewModel model)
        {
            model.Categories = (await _equipmentService.GetCategoriesAsync())
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                });

            model.Rooms = (await _equipmentService.GetRoomsAsync())
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                });

            model.Conditions = (await _equipmentService.GetConditionsAsync())
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                });
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var equipment = await _equipmentService.GetAllAsync(searchString);

            var viewModel = new EquipmentIndexViewModel
            {
                Equipment = equipment
            };

            ViewData["CurrentFilter"] = searchString;

            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            var model = new EquipmentCreateViewModel();

            await PopulateDropdowns(model);

            await PopulateDropdowns(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EquipmentCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool exists = await _equipmentService
                    .InventoryNumberExistsAsync(model.InventoryNumber);

                if (exists)
                {
                    ModelState.AddModelError(
                        nameof(model.InventoryNumber),
                        "Този инвентарен номер вече съществува.");

                    return View(model);
                }

                var equipmentDto = _mapper.Map<EquipmentCreateDto>(model);

                await _equipmentService.CreateAsync(equipmentDto);

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipment = await _equipmentService.GetByIdAsync(id.Value);

            if (equipment == null)
            {
                return NotFound();
            }

            return View(equipment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Equipment equipment)
        {
            if (id != equipment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _equipmentService.UpdateAsync(equipment);
                return RedirectToAction(nameof(Index));
            }

            return View(equipment);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipment = await _equipmentService.GetByIdAsync(id.Value);

            if (equipment == null)
            {
                return NotFound();
            }

            return View(equipment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _equipmentService.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}
