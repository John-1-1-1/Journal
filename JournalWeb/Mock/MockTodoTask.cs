using JournalWeb.Data.Table;

namespace JournalWeb.Mock;

public class MockTodoTask {
    private List<TodoTask> GetMockTasks() {
        var now = DateTime.Today;


        int diff = (7 + (now.DayOfWeek - DayOfWeek.Monday)) % 7;
        var startOfThisWeek = now.AddDays(-1 * diff);
        var startOfNextWeek = startOfThisWeek.AddDays(7);

        return new List<TodoTask> {
            new TodoTask {
                Title = "Покормить динозавра",
                Description = "Использовать только свежую растительность, проверить вольер на целостность.",
                DueDate = now.AddDays(-5),
                IsCompleted = false
            },
            new TodoTask {
                Title = "Оплатить интернет за январь",
                Description =
                    "Зайти в личный кабинет провайдера или через банковское приложение. Номер договора: 12345678.",
                DueDate = now.AddDays(-2),
                IsCompleted = false
            },

            new TodoTask {
                Title = "Созвон по проекту",
                Description = "Обсудить новый UI на Radzen и утвердить макеты карточек задач с заказчиком.",
                DueDate = now.AddHours(14), // Добавил время для теста счетчика 'h' и 'm'
                IsCompleted = false
            },
            new TodoTask {
                Title = "Купить кофе",
                Description = "Нужна арабика средней обжарки, 1кг.",
                DueDate = now.AddHours(18),
                IsCompleted = true
            },

            new TodoTask {
                Title = "Сходить в спортзал",
                Description = "Тренировка спины и плеч. Не забыть форму и бутылку для воды.",
                DueDate = now.AddDays(2),
                IsCompleted = false
            },
            new TodoTask {
                Title = "Подготовить отчет",
                Description = "Собрать данные по продажам за прошлый квартал и оформить в PDF.",
                DueDate = startOfNextWeek.AddDays(-1),
                IsCompleted = false
            },

            new TodoTask {
                Title = "Визит к стоматологу",
                Description = "Клиника 'Дент-Арт', врач Иванов. Взять с собой снимки.",
                DueDate = startOfNextWeek.AddDays(2),
                IsCompleted = false
            },
            new TodoTask {
                Title = "День рождения какого-то друга, но это не точно",
                Description = "Подумать над подарком (возможно, сертификат в магазин электроники).",
                DueDate = startOfNextWeek.AddDays(4),
                IsCompleted = false
            },

            new TodoTask {
                Title = "Пройти тех. осмотр",
                Description = "Записаться в сервис на утро, проверить тормозную систему и уровень масла.",
                DueDate = now.AddDays(20),
                IsCompleted = false
            },
            new TodoTask {
                Title = "Записаться на курсы",
                Description = "Посмотреть программу обучения по ASP.NET Core Advanced.",
                DueDate = now.AddDays(25),
                IsCompleted = false
            }
        };
    }
}