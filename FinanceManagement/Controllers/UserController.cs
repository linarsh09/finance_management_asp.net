// HTTP MVC-контроллер: связывает входящий запрос с сервисом и выбирает ответ (View, redirect или HTTP-код).
using FinanceManagement.DTO;
using FinanceManagement.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using FinanceManagement.Authentication;

namespace FinanceManagement.Controllers;

public class UserController : Controller
{
    // Этот класс обслуживает страницы регистрации, входа, выхода, подтверждения
    // адреса почты и восстановления пароля. IUserService проверяет пользователя
    // и пароль; IEmailConfirmationService работает с кодом подтверждения;
    // IPasswordResetService отправляет код восстановления и меняет пароль.
    // После входа контроллер создаёт данные, по которым приложение узнаёт
    // пользователя в следующих запросах. Все страницы этого класса находятся
    // в Views/User/ и обычно переходят друг к другу через RedirectToAction.
    private readonly IUserService _userService;

    public UserController(
        IUserService userService,
        IEmailConfirmationService emailConfirmation,
        IPasswordResetService passwordReset)
    {
        _userService = userService;
        _emailConfirmation = emailConfirmation;
        _passwordReset = passwordReset;
    }

    /// <summary>
    /// Показывает пустую форму регистрации (Views/User/Registry.cshtml).
    /// При открытии страницы пользователь ещё не создаётся.
    /// </summary>
    [HttpGet]
    public IActionResult Registry()
    {
        return View(new CreateUserDto());
    }

    /// <summary>
    /// Принимает имя входа, email и пароль из формы регистрации. Сначала
    /// проверяет заполнение формы, затем передаёт данные в IUserService для
    /// создания пользователя. Если регистрация не удалась, возвращает форму
    /// с ошибкой. Если удалась, просит IEmailConfirmationService отправить код
    /// на почту и перенаправляет на страницу ConfirmEmail, передав туда email.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registry(CreateUserDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var result = await _userService.RegisterAsync(dto);

        if (!result.Success || result.User is null)
        {
            ModelState.AddModelError(
                result.Field ?? string.Empty,
                result.Error ?? "Не удалось зарегистрироваться.");

            return View(dto);
        }

        var sending = await _emailConfirmation.SendCodeAsync(
            result.User.Email);

        if (sending.Success)
        {
            TempData["SuccessMessage"] =
                "Код отправлен на вашу почту.";
        }
        else
        {
            TempData["ErrorMessage"] = sending.Error;
        }

        return RedirectToAction(
            nameof(ConfirmEmail),
            new { email = result.User.Email });
    }

    /// <summary>
    /// Показывает форму входа (Views/User/Login.cshtml); проверка пароля здесь
    /// не выполняется, она происходит после отправки формы.
    /// </summary>
    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginDto());
    }

    /// <summary>
    /// Принимает имя входа и пароль. Просит IUserService проверить их. При неверных
    /// данных снова показывает форму и сообщение об ошибке. При успехе вызывает
    /// SignInAsync, чтобы сохранить пользователя в сессии, затем перенаправляет
    /// на главную страницу (Home/Index).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var result = await _userService.LoginAsync(dto);

        if (!result.Success || result.User is null)
        {
            ModelState.AddModelError(
                result.Field ?? string.Empty,
                result.Error ?? "Не удалось войти.");

            return View(dto);
        }

        await SignInAsync(result.User);

        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// Завершает текущий вход, удаляя данные аутентификации из сессии, и
    /// перенаправляет пользователя на форму входа (Login).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            SessionAuthenticationHandler.SchemeName);

        return RedirectToAction(nameof(Login));
    }

    /// <summary>
    /// Создаёт набор сведений о вошедшем пользователе: его ID, имя, email и номер
    /// версии сессии. Передаёт эти сведения ASP.NET Core, который сохраняет вход.
    /// В последующих запросах контроллеры используют ID, чтобы обращаться к
    /// данным именно этого пользователя.
    /// </summary>
    private Task SignInAsync(AuthenticatedUser user)
    {
        var claims = new[]
        {
        new Claim(
            ClaimTypes.NameIdentifier,
            user.Id.ToString()),

        new Claim(ClaimTypes.Name, user.Login),

        new Claim(ClaimTypes.Email, user.Email),

        new Claim(
            "SessionVersion",
            user.SessionVersion.ToString())
        };



        var identity = new ClaimsIdentity(
            claims,
            SessionAuthenticationHandler.SchemeName);

        return HttpContext.SignInAsync(
            SessionAuthenticationHandler.SchemeName,
            new ClaimsPrincipal(identity));
    }
    private readonly IEmailConfirmationService _emailConfirmation;

    /// <summary>
    /// Показывает форму подтверждения почты (Views/User/ConfirmEmail.cshtml).
    /// Email передаётся в адресе страницы после регистрации, поэтому форма может
    /// сразу показать, для какого адреса вводится код.
    /// </summary>
    [HttpGet]
    public IActionResult ConfirmEmail(string? email)
    {
        return View(new ConfirmEmailDto
        {
            Email = email ?? string.Empty
        });
    }

    /// <summary>
    /// Принимает email и код из формы. Передаёт их IEmailConfirmationService,
    /// который проверяет код и отмечает адрес подтверждённым. При ошибке
    /// возвращает форму с сообщением; при успехе сообщает о подтверждении и
    /// отправляет пользователя на Login.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmEmail(ConfirmEmailDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _emailConfirmation.ConfirmAsync(model);

        if (!result.Success)
        {
            ModelState.AddModelError(
                result.Field ?? string.Empty,
                result.Error ?? "Не удалось подтвердить почту.");

            return View(model);
        }

        TempData["SuccessMessage"] =
            "Почта подтверждена. Теперь войдите в аккаунт.";

        return RedirectToAction(nameof(Login));
    }

    /// <summary>
    /// Принимает email с формы повторной отправки кода и просит
    /// IEmailConfirmationService выслать новый код. Добавляет сообщение о
    /// результате и открывает страницу ConfirmEmail для того же email.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendEmailCode(
        RequestEmailCodeDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(
                "ConfirmEmail",
                new ConfirmEmailDto { Email = model.Email });
        }

        var result = await _emailConfirmation.SendCodeAsync(model.Email);

        if (result.Success)
        {
            TempData["SuccessMessage"] = "Новый код отправлен.";
        }
        else
        {
            TempData["ErrorMessage"] = result.Error;
        }

        return RedirectToAction(
            nameof(ConfirmEmail),
            new { email = model.Email });
    }

    private readonly IPasswordResetService _passwordReset;

    /// <summary>
    /// Показывает форму восстановления пароля (Views/User/ForgotPassword.cshtml).
    /// Пользователь указывает email, на который должен прийти код.
    /// </summary>
    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordDto());
    }

    /// <summary>
    /// Принимает email и просит IPasswordResetService отправить код для смены
    /// пароля. При ошибке возвращает форму с пояснением. При успешной обработке
    /// показывает нейтральное сообщение и перенаправляет на ResetPassword,
    /// передавая email для следующего шага.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _passwordReset.SendCodeAsync(model);

        if (!result.Success)
        {
            ModelState.AddModelError(
                result.Field ?? string.Empty,
                result.Error ?? "Проверьте введённые данные.");

            return View(model);
        }

        TempData["SuccessMessage"] =
            "Если адрес зарегистрирован и почта подтверждена, " +
            "на него отправлен код. Проверьте также папку «Спам». " +
            "Повторный запрос доступен через минуту.";

        return RedirectToAction(
            nameof(ResetPassword),
            new { email = model.Email.Trim() });
    }

    /// <summary>
    /// Показывает форму установки нового пароля (Views/User/ResetPassword.cshtml).
    /// Email переносится из предыдущего шага; пользователь вводит код из письма
    /// и новый пароль.
    /// </summary>
    [HttpGet]
    public IActionResult ResetPassword(string? email)
    {
        return View(new ResetPasswordDto
        {
            Email = email ?? string.Empty
        });
    }

    /// <summary>
    /// Принимает email, код из письма и новый пароль. Передаёт данные
    /// IPasswordResetService для проверки кода и изменения пароля. При ошибке
    /// снова показывает форму. При успехе завершает текущий вход, сообщает об
    /// изменении и направляет на Login, где нужно войти с новым паролем.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _passwordReset.ResetAsync(model);

        if (!result.Success)
        {
            ModelState.AddModelError(
                result.Field ?? string.Empty,
                result.Error ?? "Не удалось изменить пароль.");

            return View(model);
        }

        await HttpContext.SignOutAsync(
            SessionAuthenticationHandler.SchemeName);

        TempData["SuccessMessage"] =
            "Пароль изменён. Войдите с новым паролем.";

        return RedirectToAction(nameof(Login));
    }
}
