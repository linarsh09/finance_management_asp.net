// HTTP MVC-контроллер: связывает входящий запрос с сервисом и выбирает ответ (View, redirect или HTTP-код).
using FinanceManagement.Models;
using FinanceManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FinanceManagement.Controllers;

[Authorize]
public class AccountsController : Controller
{
    // Этот класс обслуживает страницы счетов. Он принимает формы из браузера,
    // передаёт работу с данными в IAccountService и возвращает страницы или
    // перенаправления. Номер владельца берётся из данных текущего входа,
    // поэтому форма не может сама указать, кому сохранить счёт.
    private readonly IAccountService _accountService;

    public AccountsController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    /// <summary>
    /// Показывает пустую форму создания счёта (Views/Accounts/Create.cshtml).
    /// Здесь данные ещё не сохраняются: браузер только получает поля ввода.
    /// </summary>
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateAccountViewModel());
    }

    /// <summary>
    /// Принимает заполненную форму со страницы создания счёта. Сначала берёт
    /// номер пользователя из текущего входа и проверяет поля формы. Если поля
    /// неверны, снова показывает форму с введёнными значениями и ошибками.
    /// Если всё верно, просит IAccountService создать счёт для этого пользователя
    /// и отправляет браузер на главную страницу (Home/Index).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateAccountViewModel model)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return Challenge();
        }

        var useDefaultName = string.IsNullOrWhiteSpace(model.Name);
        model.Name = useDefaultName ? "Счет" : model.Name!.Trim();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (useDefaultName)
        {
            var suffix = 0;
            var candidate = "счет";
            while (await _accountService.ExistsByNameAsync(userId, candidate))
            {
                candidate = $"счет {++suffix}";
            }

            model.Name = candidate;
        }
        else if (await _accountService.ExistsByNameAsync(userId, model.Name))
        {
            ModelState.AddModelError(nameof(model.Name),
                "Счёт с таким названием уже существует");
            return View(model);
        }

        await _accountService.CreateAsync(userId, model);

        return RedirectToAction("Index", "Home");
    }
}
