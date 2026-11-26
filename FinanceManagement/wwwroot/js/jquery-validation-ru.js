// Русские стандартные сообщения для jquery-validation.
(() => {
    if (!window.jQuery?.validator) return;

    window.jQuery.extend(window.jQuery.validator.messages, {
        required: "Заполните это поле.",
        remote: "Исправьте это поле.",
        email: "Введите корректный адрес электронной почты.",
        url: "Введите корректный URL.",
        date: "Введите корректную дату.",
        dateISO: "Введите корректную дату в формате ГГГГ-ММ-ДД.",
        number: "Введите число.",
        digits: "Введите только цифры.",
        creditcard: "Введите корректный номер карты.",
        equalTo: "Введите такое же значение ещё раз.",
        maxlength: window.jQuery.validator.format("Введите не более {0} символов."),
        minlength: window.jQuery.validator.format("Введите не менее {0} символов."),
        rangelength: window.jQuery.validator.format("Введите от {0} до {1} символов."),
        range: window.jQuery.validator.format("Введите значение от {0} до {1}."),
        max: window.jQuery.validator.format("Введите значение не больше {0}."),
        min: window.jQuery.validator.format("Введите значение не меньше {0}.")
    });
})();
