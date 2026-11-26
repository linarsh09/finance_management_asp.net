// HTTP MVC-контроллер: связывает входящий запрос с сервисом и выбирает ответ (View, redirect или HTTP-код).
using FinanceManagement.Models;
using FinanceManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace FinanceManagement.Controllers;

public class HomeController : Controller
{
    // Этот класс отвечает за главную страницу и общие страницы сайта. Для главной
    // он просит IAccountService подготовить остатки и сводки счетов пользователя.
    private readonly IAccountService _accountService;

    public HomeController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    /// <summary>
    /// Показывает главную страницу после входа (Views/Home/Index.cshtml).
    /// Берёт номер пользователя из текущего входа, отмечает время посещения
    /// в сессии и просит IAccountService подготовить сводки его счетов.
    /// Передаёт эти сводки странице. Если номер пользователя получить нельзя,
    /// просит ASP.NET повторить вход.
    /// </summary>
    [Authorize]
    public async Task<IActionResult> Index()
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return Challenge();
        }

        HttpContext.Session.SetString(
            "LastDashboardVisitUtc",
            DateTimeOffset.UtcNow.ToString("O"));

        var accounts = await _accountService
            .GetSummariesAsync(userId);

        return View(accounts);
    }

    /// <summary>
    /// Формирует имя записи кэша со сводкой счетов конкретного пользователя.
    /// Сервисы используют это имя, чтобы удалить старую сводку после изменения
    /// счёта, операции или перевода.
    /// </summary>
    public static string DashboardCacheKey(int userId)
    {
        return $"dashboard:accounts:{userId}";
    }

    /// <summary>
    /// Показывает статичную страницу конфиденциальности
    /// (Views/Home/Privacy.cshtml). Данные из базы для неё не запрашиваются.
    /// </summary>
    public IActionResult Privacy()
    {
        return View();
    }

    /// <summary>
    /// Показывает страницу общей ошибки (Views/Home/Error.cshtml). Добавляет
    /// номер запроса, чтобы его можно было сопоставить с записью в журнале.
    /// Страница не сохраняется в кэше браузера, потому что ошибка относится
    /// только к конкретному запросу.
    /// </summary>
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }
}
