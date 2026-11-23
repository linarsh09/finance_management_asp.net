// HTTP MVC-контроллер: связывает входящий запрос с сервисом и выбирает ответ (View, redirect или HTTP-код).
using FinanceManagement.Models;
using FinanceManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace FinanceManagement.Controllers;

[Authorize]
public class TransfersController : Controller
{
    // Этот класс обслуживает создание и удаление переводов между счетами.
    // Правила перевода и изменение балансов выполняет ITransferService. Контроллер
    // готовит списки счетов для формы и показывает результат его работы.
    private readonly ITransferService _transferService;

    public TransfersController(ITransferService transferService)
    {
        _transferService = transferService;
    }

    /// <summary>
    /// Открывает форму перевода (Views/Transfers/Create.cshtml). Загружает счета
    /// текущего пользователя и передаёт один список как для счёта-источника,
    /// так и для счёта-получателя.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
        {
            return Challenge();
        }

        await LoadAccountsAsync(userId);

        return View(new CreateTransferViewModel());
    }

    /// <summary>
    /// Принимает выбранные исходный и целевой счета, сумму и остальные поля формы.
    /// При корректных полях просит ITransferService выполнить перевод. Сервис
    /// проверяет правила и сохраняет изменение. Если проверка или операция
    /// не удалась, контроллер снова показывает форму с введёнными данными,
    /// сообщением об ошибке и списками счетов. При успехе показывает сообщение
    /// и отправляет пользователя на главную страницу.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateTransferViewModel model)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
        {
            return Challenge();
        }

        if (ModelState.IsValid)
        {
            var result = await _transferService.CreateAsync(
                userId, model);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Перевод сохранён";

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(
                result.Field ?? string.Empty,
                result.Error ?? "Не удалось сохранить перевод");
        }

        await LoadAccountsAsync(userId);

        return View(model);
    }

    /// <summary>
    /// Получает номер перевода из кнопки удаления и просит ITransferService
    /// отменить его для текущего пользователя. Показывает сообщение о результате
    /// и возвращает браузер в историю операций (Transactions/Index).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
        {
            return Challenge();
        }

        var result = await _transferService.DeleteAsync(id, userId);

        if (result.Success)
        {
            TempData["SuccessMessage"] = "Перевод удалён";
        }
        else
        {
            TempData["ErrorMessage"] =
                result.Error ?? "Не удалось удалить перевод";
        }

        return RedirectToAction("Index", "Transactions");
    }

    /// <summary>
    /// Запрашивает счета пользователя у ITransferService, формирует для каждого
    /// подпись с названием и валютой и передаёт варианты в форму перевода.
    /// Оба списка строятся из одного набора счетов.
    /// </summary>
    private async Task LoadAccountsAsync(int userId)
    {
        var accounts = await _transferService.GetAccountsAsync(userId);

        var items = accounts
            .Select(a => new
            {
                a.Id,
                Label = a.Name + " (" + a.CurrencyCode + ")"
            })
            .ToList();

        ViewBag.FromAccounts = new SelectList(items, "Id", "Label");
        ViewBag.ToAccounts = new SelectList(items, "Id", "Label");
    }
}
