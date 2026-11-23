// HTTP MVC-контроллер: связывает входящий запрос с сервисом и выбирает ответ (View, redirect или HTTP-код).
using FinanceManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using FinanceManagement.Services;

namespace FinanceManagement.Controllers;

[Authorize]
public class TransactionsController : Controller
{
    // Этот класс обслуживает историю доходов и расходов, а также формы их
    // добавления, изменения и удаления. Проверку баланса и сохранение выполняет
    // ITransactionService; контроллер получает результат и решает, какую страницу
    // показать дальше. Во всех действиях номер пользователя берётся из текущего
    // входа, чтобы запрос затрагивал только его счета и операции.
    private readonly ITransactionService _transactionService;

    public TransactionsController(
        ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    /// <summary>
    /// Показывает историю операций (Views/Transactions/Index.cshtml). Параметры
    /// dateFrom, dateTo и accountId приходят из фильтров на странице. Метод
    /// передаёт их и номер пользователя в ITransactionService, который возвращает
    /// подходящие операции, суммы по валютам и список счетов. Контроллер передаёт
    /// эти данные странице, чтобы она вывела историю и оставила выбранные фильтры.
    /// Если указанный счёт не найден среди счетов пользователя, возвращает 404.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
    DateOnly? dateFrom,
    DateOnly? dateTo,
    int? accountId)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
        {
            return Challenge();
        }

        var page = await _transactionService.GetHistoryAsync(
            userId,
            dateFrom,
            dateTo,
            accountId,
            ModelState.IsValid);

        if (page.AccountNotFound)
        {
            return NotFound();
        }

        if (page.ErrorMessage is not null)
        {
            ModelState.AddModelError(
                string.Empty, page.ErrorMessage);
        }

        HttpContext.Session.SetString(
            "LastTransactionsVisitUtc",
            DateTimeOffset.UtcNow.ToString("O"));

        ViewBag.DateFrom = dateFrom?.ToString("yyyy-MM-dd");
        ViewBag.DateTo = dateTo?.ToString("yyyy-MM-dd");
        ViewBag.CurrencyTotals = page.Totals;

        var accounts = page.Accounts
            .Select(a => new
            {
                a.Id,
                Label = a.Name + " (" + a.CurrencyCode + ")"
            })
            .ToList();

        ViewBag.Accounts = new SelectList(
            accounts, "Id", "Label", accountId);

        return View(page.Operations);
    }

    /// <summary>
    /// Открывает пустую форму новой операции (Views/Transactions/Create.cshtml).
    /// Загружает счета и категории пользователя через ITransactionService и
    /// передаёт их форме как варианты для выпадающих списков.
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

        await LoadListsAsync(userId);

        return View(new CreateTransactionViewModel());
    }

    /// <summary>
    /// Принимает заполненную форму новой операции: счёт, категорию, сумму, дату
    /// и примечание. Сначала проверяет поля, затем поручает ITransactionService
    /// проверить правила операции (включая доступность выбранных данных и баланс)
    /// и сохранить её. При любой ошибке снова показывает форму, сохранив введённые
    /// значения и заново загрузив списки счетов/категорий. При успехе показывает
    /// сообщение и перенаправляет на главную страницу.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Create(
    CreateTransactionViewModel model)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            await LoadListsAsync(userId);
            return View(model);
        }

        var result = await _transactionService.CreateAsync(userId, model);

        if (!result.Success)
        {
            ModelState.AddModelError(
                result.Field ?? string.Empty,
                result.Error ?? "Не удалось сохранить операцию");

            await LoadListsAsync(userId);
            return View(model);
        }

        TempData["SuccessMessage"] = "Операция сохранена";

        return RedirectToAction("Index", "Home");
    }
    /// <summary>
    /// Запрашивает у ITransactionService счета и категории текущего пользователя,
    /// подписывает их понятными названиями и кладёт в ViewBag. Эти списки нужны
    /// формам Create.cshtml и Edit.cshtml для выбора счёта и категории.
    /// </summary>
    private async Task LoadListsAsync(int userId)
    {
        var accounts = await _transactionService
            .GetAccountsAsync(userId);

        var categories = await _transactionService
            .GetCategoriesAsync(userId);

        var accountItems = accounts.Select(a => new
        {
            a.Id,
            Label = a.Name + " (" + a.CurrencyCode + ")"
        }).ToList();

        var categoryItems = categories.Select(c => new
        {
            c.Id,
            Label = c.Name +
                (c.Type == TransactionType.Income
                    ? " — доход"
                    : " — расход")
        }).ToList();

        ViewBag.Accounts = new SelectList(
            accountItems, "Id", "Label");

        ViewBag.Categories = new SelectList(
            categoryItems, "Id", "Label");
    }

    /// <summary>
    /// Открывает форму изменения операции с номером id. Запрашивает у
    /// ITransactionService данные операции только для текущего пользователя.
    /// Если операция отсутствует или принадлежит другому пользователю, показывает
    /// 404. Иначе заполняет форму текущими значениями, добавляет списки счетов и
    /// категорий и показывает Views/Transactions/Edit.cshtml.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
        {
            return Challenge();
        }

        var model = await _transactionService.GetEditModelAsync(
            id, userId);

        if (model is null)
        {
            return NotFound();
        }

        await LoadListsAsync(userId);

        ViewBag.TransactionId = id;

        return View(model);
    }

    /// <summary>
    /// Принимает изменённые поля операции и её номер id. Если поля корректны,
    /// передаёт их ITransactionService, который проверяет возможность изменения
    /// и сохраняет результат. При успехе сообщает об изменении и возвращает
    /// в историю. Если проверка или сохранение не удались, показывает форму ещё
    /// раз с введёнными значениями, списками выбора и текстом ошибки.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        CreateTransactionViewModel model)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
        {
            return Challenge();
        }

        if (ModelState.IsValid)
        {
            var result = await _transactionService.EditAsync(
                id, userId, model);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Операция изменена";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                result.Field ?? string.Empty,
                result.Error ?? "Не удалось изменить операцию");
        }

        await LoadListsAsync(userId);
        ViewBag.TransactionId = id;

        return View(model);
    }

    /// <summary>
    /// Получает номер операции из кнопки удаления в истории и просит
    /// ITransactionService удалить её для текущего пользователя. Сервис проверяет,
    /// что удаление допустимо. Контроллер кладёт сообщение об успехе или ошибке
    /// во временное хранилище сообщений и возвращает пользователя в историю.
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

        var result = await _transactionService.DeleteAsync(id, userId);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Операция удалена";

        return RedirectToAction(nameof(Index));
    }
}
