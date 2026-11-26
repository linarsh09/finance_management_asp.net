// HTTP MVC-контроллер: связывает входящий запрос с сервисом и выбирает ответ (View, redirect или HTTP-код).
using FinanceManagement.Models;
using FinanceManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FinanceManagement.Controllers;

[Authorize]
public class CategoriesController : Controller
{
    // Этот класс отвечает за страницы категорий расходов и доходов. Для чтения
    // и сохранения он обращается к ICategoryService. Номер пользователя берётся
    // из текущего входа, поэтому список и новые категории относятся к владельцу.
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>
    /// Открывает список категорий (Views/Categories/Index.cshtml). Запрашивает
    /// у ICategoryService категории текущего пользователя и передаёт список
    /// странице для отображения.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return Challenge();
        }

        var categories = await _categoryService
            .GetByUserIdAsync(userId);

        return View(categories);
    }

    /// <summary>
    /// Показывает пустую форму добавления категории
    /// (Views/Categories/Create.cshtml). Ничего не записывает в базу данных.
    /// </summary>
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateCategoryViewModel());
    }

    /// <summary>
    /// Принимает данные с формы новой категории. Если проверка полей не пройдена,
    /// возвращает ту же форму вместе с введёнными значениями и сообщениями об
    /// ошибках. Иначе просит ICategoryService сохранить категорию для текущего
    /// пользователя и перенаправляет на список категорий (Index).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateCategoryViewModel model)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _categoryService.CreateAsync(userId, model);

        return RedirectToAction(nameof(Index));
    }
}
