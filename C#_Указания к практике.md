Программирование на C# 
Лучшим способом показать, как язык C# и архитектурные подходы помогают справляться с ростом сложности приложения, является сквозной проект, когда код развивается от занятия к занятию, становится понятно, зачем нужны интерфейсы, дженерики и LINQ и другие элементы языка. В качестве сквозного проекта для консольной разработки в этом руководстве рассматривается «Персональный финансовый трекер» (FinTrack CLI). Эта предметная область понятна каждому, в ней естественно возникают разные типы данных, расчеты, аналитика, сохранение истории и внешние API. Далее в указаниях каждого модуля приведена эволюция этого проекта от первого до последнего занятия.
Модули 1–4: основы понимания структуры проекта с четко очерченными рамками, внутри которых нужно писать базовые алгоритмы руками.
Модули 5–10: реализация архитектуры приложения, потребуется самостоятельно связывать интерфейсы, проектировать фабрики, настраивать полиморфную сериализацию и писать асинхронные потоки, опираясь на базу первой половины курса.
Указания для выполнения практических заданий
Шаблоны для выполнения практических заданий находятся в папке Templates в папках m1, m2 … m10 соответствующим заданиям каждого модуля. Требуется их изучить и дополнить согласно заданию модуля. 
Порядок действий
Процесс стандартный для любой версии Visual Studio (2022/2026):
1.	На Занятии 1: вы открываете Visual Studio, нажимаете Создать проект -> Консольное приложение (Console App), называете решение FinTrack, а проект — FinTrack.
2.	Связь с Git: вы прямо в студии нажимаете Git -> Создать репозиторий Git, делаете его Private и публикуете к себе на GitHub. Добавляете преподавателя в Collaborators – nikitaOsipof
3.	Использование шаблонов преподавателя:
o	вы заходите в репозиторий преподавателя на GitHub через браузер.
o	Открываете папку m1, копируете мышкой содержимое исходного файла упражнения.
o	Возвращаетесь в свою студию, вставляете этот код в свой файл реализации и начинаете выполнять задание.
4.	И так далее для каждого модуля, например, на занятии модуля 5:
o	вы создаете в своем проекте руками папки Models и Factories.
o	Заходите на GitHub преподавателя в папку m5, копируете оттуда «голый» текст интерфейса IWithdrawalStrategy.cs , создаете у себя в студии файл с таким же именем и вставляете текст туда.
Таким образом, вы развиваете основной проект FinTrack – сквозное приложение.
В результате готовое приложение FinTrack CLI должно иметь следующую структуру папок:
FinTrack/
├── FinTrack.sln                  # Файл решения (Solution)
├── FinTrack/                     # Основной проект приложения
│   ├── FinTrack.csproj           # Файл настроек (здесь включается <Nullable>)
│   ├── Program.cs                # Точка входа (только главное меню и цикл)
│   ├── Models/                   # Папка с сущностями данных
│   │   ├── Account.cs            # Класс счета (Композиция со Стратегией)
│   │   └── Transaction.cs        # Класс транзакции (enum внутри или рядом)
│   ├── Models/Decorators/        # Папка с паттерном Декоратор
│   │   ├── AccountDecorator.cs   # Базовый абстрактный декоратор
│   │   └── BankCardDecorator.cs  # Декоратор карты (Валидация по Луну)
│   ├── Factories/                # Папка с паттерном Фабрика
│   │   └── AccountFactory.cs     # Создание стратегий счетов
│   ├── Services/                 # Бизнес-логика и сервисы
│   │   ├── AnalyticsService.cs   # Отчеты на LINQ
│   │   ├── CurrencyService.cs    # Асинхронная сеть (HttpClient)
│   │   └── JsonStorageService.cs # Запись/чтение файлов JSON
│   ├── Diagnostics/              # Обработка ошибок и логирование
│   │   ├── FileLogger.cs         # Логгер с интерфейсом IDisposable
│   │   └── Exceptions.cs         # Кастомные исключения (Луна, баланс)
│   └── Events/                   # Аргументы событий
│       └── TransactionEventArgs.cs
└── Module01_Warmup/              # Второй проект в решении для разминок
    ├── Module01_Warmup.csproj
    └── Program.cs                # пишется изолированный алгоритм Луна (модуль 3)
	Обратите внимание, что вместо папок по дням занятий или модулям, в Обозревателе решений (Solution Explorer) вы формируете структуру, распределенную по слоям архитектуры (доменам) приложения.
Модуль 1. Прототипирование ядра расчетов
Бизнес-задача. Финтех-стартап разрабатывает MVP (минимально жизнеспособный продукт) для персонального учета финансов. Заказчику требуется проверить базовую математическую модель системы: умеет ли программа корректно инициализировать баланс кошелька, проводить одну изолированную операцию и выводить отчетность.
Постановка задачи
Реализовать консольный модуль, который запрашивает у пользователя стартовый остаток по счету (баланс). 
Затем система должна принять параметры одной транзакции: сумму, тип движения средств (начисление/списание), текстовую категорию и примечание. 
Программа обязана выполнить арифметический пересчет остатка, защитить ввод от некорректных символов при помощи decimal.TryParse и вывести итоговый финансовый чек, отформатированный по стандарту денежных сумм (:N2).
Стартовый шаблон кода
Настройки проекта: <Nullable>disable</Nullable>
Требуется рассчитать стартовый остаток и параметры одной транзакции, безопасно распарсить числа и сформировать форматированный финансовый чек.
Файл ex01.cs
using System;
using System.Globalization;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        // Настройка кодировки для корректного вывода символа рубля и кириллицы
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "FinTrack MVP v0.1 — Расчетное ядро";

        Console.WriteLine("=== Финансовое ядро FinTrack MVP ===\n");

        Console.Write("Введите стартовый остаток по счету (руб.): ");
        string balanceInput = Console.ReadLine();

        // Задание: заменить Parse на безопасный decimal.TryParse с проверкой на отрицательное число
        decimal currentBalance = decimal.Parse(balanceInput, CultureInfo.InvariantCulture);

        Console.WriteLine($"Текущий баланс инициализирован: {currentBalance:N2} ₽\n");

        // TODO: 1. Запросить параметры транзакции: тип (1 - Начисление, 2 - Списание), сумму, категорию и примечание.
        // TODO: 2. Выполнить валидацию ввода (сумма должна быть строго больше нуля).
        // TODO: 3. Пересчитать остаток на счете и вывести официальный финансовый чек на экран.

        Console.WriteLine("\nДля завершения работы MVP нажмите Enter...");
        Console.ReadLine();
    }
}
Модуль 2. Проектирование локального журнала транзакций
Бизнес-задача. Заказчик расширяет требования: система должна поддерживать непрерывный учет множества операций в рамках одной сессии работы программы. Пользователь должен иметь возможность управлять историей действий через интерактивный интерфейс командной строки (CLI) и выполнять поиск по архиву данных.
Постановка задачи
Организовать циклическую работу программы через интерактивное меню командной строки. 
Хранение истории транзакций реализовать в памяти устройства, используя структуру из 4 параллельных индексированных массивов фиксированной емкости (лимит — 100 записей). 
Внедрить в меню бизнес-функции: внесение новой транзакции (с автоматическим пересчетом текущего остатка счета), вывод полной таблицы истории операций и модуль контекстного поиска по архиву описаний без учета регистра букв. 
Реализовать защиту приложения от падения при переполнении лимита памяти.
Уточнение про термин «параллельные массивы» (parallel arrays) 
Параллельные массивы называют так потому, что они лежат в памяти независимо друг от друга, но строго синхронизированы между собой по индексам (как будто строки «идут параллельно»). Когда вы будете писать процедурный код на этом занятии, у вас нет единого объекта транзакции и поэтому данные одной операции вы вынуждены «размазывать» по разным массивам под одним и тем же номером i, например:
•	amounts[3] — содержит сумму 4-й транзакции.
•	categories[3] — содержит категорию 4-й транзакции.
•	descriptions[3] — содержит описание 4-й транзакции.
Стартовый шаблон кода
Настройки проекта: <Nullable>disable</Nullable>
Требуется написать циклическое меню CLI, организовать учет истории в параллельных массивах и реализовать модуль контекстного поиска по подстроке.
Файл ex02.cs
using System;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        // Лимитированная память локального журнала MVP
        const int MaxTransactions = 100;
        decimal[] amounts = new decimal[MaxTransactions];
        bool[] isIncome = new bool[MaxTransactions];
        string[] categories = new string[MaxTransactions];
        string[] descriptions = new string[MaxTransactions];
        
        int transactionCount = 0;
        decimal currentBalance = 0m;

        bool isRunning = true;
        while (isRunning)
        {
            Console.Clear();
            Console.WriteLine("=== Локальный журнал транзакций FinTrack CLI ===");
            Console.WriteLine($"Текущий остаток по счету: {currentBalance:N2} ₽");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("1. Зафиксировать транзакцию");
            Console.WriteLine("2. Вывести полную ведомость истории");
            Console.WriteLine("3. Контекстный поиск по примечаниям");
            Console.WriteLine("0. Завершить сессию");
            Console.Write("\nВыберите пункт меню: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    // TODO: Проверить лимит transactionCount < MaxTransactions.
                    // TODO: Считать параметры транзакции, записать в массивы по индексу transactionCount.
                    // TODO: Обновить currentBalance и увеличить transactionCount на 1.
                    break;
                case "2":
                    // TODO: Оформить вывод истории в виде аккуратной таблицы циклом от 0 до transactionCount.
                    Console.ReadLine();
                    break;
                case "3":
                    // TODO: Запросить ключевое слово. Найти совпадения в массиве descriptions без учета регистра букв.
                    Console.ReadLine();
                    break;
                case "0":
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Ошибка: неизвестный пункт меню. Нажмите Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
Модуль 3. Разработка автономного криптографического валидатора
Бизнес-задача. При подготовке к интеграции с банковским сектором компании требуется независимый модуль проверки подлинности номеров пластиковых карт. Алгоритм должен отсекать случайные опечатки пользователей, ошибочно введенные знаки и защищать систему от отправки неверных запросов на платежные шлюзы.
Постановка задачи
В отдельном вспомогательном проекте решения (Module01_Warmup) разработать изолированный сервисный метод IsValidCardNumber. Метод должен принимать строковый номер карты, очищать его от форматирующих символов (пробелы, дефисы) и проводить криптографическую валидацию по международному стандарту ISO/IEC 7812 (алгоритм Луна). 
Реализовать алгоритм в императивном стиле на базе циклов и посимвольного анализа (char). 
Метод должен возвращать логический флаг (true/false) и успешно пройти пакет автоматических тестов на валидных и невалидных картах.
Уточнение нумерации проекта Module01_Warmup
Именование проекта с префиксом Module01 (а не Module03, хотя само занятие третье) — это методический и технический прием разделения кода, у которого есть архитектурная причина разделение по проектам, а не по номерам модулей. В рамках занятий вы работаете в одном общем Решении (Solution) FinTrack.sln. Основной проект FinTrack развивается непрерывно сквозным образом с 1 по 10 занятие, но для изолированных, тренировочных задач (разминок) создавать под каждое занятие отдельный проект избыточно — это раздует структуру папок. Поэтому все разминочные задачи курса группируются в один-два вспомогательных проекта по крупным учебным блокам (модулям программы). Проект Module01_Warmup — это первый блок «Базовый синтаксис и алгоритмизация» (куда входят темы переменных, циклов, массивов и методов с 1 по 3 занятие).
Стартовый шаблон кода
Настройки проекта: <Nullable>disable</Nullable>
Требуется создать в рамках единого решения второй проект Module01_Warmup. Написать чистый алгоритм Луна для проверки карт без использования высокоуровневого LINQ, отработать пошаговую отладку.
Файл ex03.cs
using System;

namespace CardValidatorWarmup;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Пакет тестовых данных для верификации алгоритма
        string[] testCards = {
            "2200 7001 2345 6781", // Валидная карта Мир
            "4111 1111 1111 1111", // Валидная карта Visa
            "4111 1111 1111 1112", // Невалидная (ошибка контрольной цифры)
            "4111 1111 111A 1111"  // Невалидная (посторонний символ)
        };

        foreach (string card in testCards)
        {
            bool isValid = IsValidCardNumber(card);
            Console.WriteLine($"Анализ карты: {card,-22} -> {(isValid ? "VALID" : "INVALID")}");
        }
    }

    public static bool IsValidCardNumber(string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber)) return false;

        // TODO: 1. Выполнить замену пробелов и дефисов через Replace.
        // TODO: 2. Проверить промышленный лимит длины номера (от 13 до 19 символов).
        // TODO: 3. Реализовать цикл for справа налево. Переводить char в int через разность кодировок (c - '0').
        // TODO: 4. Удваивать каждую вторую цифру. Если результат > 9, вычитать 9.
        // TODO: 5. Проверить, что итоговая сумма кратна 10 (sum % 10 == 0).

        return false;
    }
}
Модуль 4. Объектное моделирование и инкапсуляция домена
Бизнес-задача. Проект «задыхается» в рамках процедурного кода и параллельных массивов — при добавлении новых атрибутов (даты, уникальных ID) система теряет стабильность. Заказчик требует перевести ядро системы на объектно-ориентированную парадигму (ООП) для защиты целостности данных, а также активировать режим строгой проверки указателей на пустые значения (Nullable), чтобы гарантировать стабильность приложения при обработке пустых строк.
Постановка задачи
Провести рефакторинг кода. Полностью ликвидировать параллельные массивы. Спроектировать строго инкапсулированные классы предметной области:
1.	Transaction — модель данных одной операции, содержащая автоматический Guid Id, DateTime Date, enum-тип операции, категорию, описание и сумму. Внедрить бизнес-валидацию в сеттер суммы (запрет установки значений ≤ 0).
2.	Account — сущность счета, которая полностью скрывает внутри себя коллекцию List<Transaction>. Изменение баланса (Balance) должно быть защищено от внешнего вмешательства (доступен только private set). Баланс пересчитывается строго внутри класса при вызове метода добавления транзакции.
В файле конфигурации проекта .csproj принудительно активировать режим <Nullable>enable</Nullable> и вычистить все предупреждения компилятора.
Стартовый шаблон кода
Настройки проекта: принудительно включается <Nullable>enable</Nullable>.
Требуется: переписать архитектуру. Заменить массивы на полноценные классы-модели. Скрыть баланс и коллекцию транзакций внутри сущности Account с помощью инкапсуляции.
Файл: Models/Transaction.cs
using System;

namespace FinTrack.Models;

public enum TransactionType { Income, Expense }

public class Transaction
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime Date { get; init; } = DateTime.Now;
    public TransactionType Type { get; set; }
    public string Category { get; set; } = "Разное";
    public string Description { get; set; } = string.Empty;

    private decimal _amount;
    public decimal Amount
    {
        get => _amount;
        set
        {
            // Бизнес-валидация домена
            if (value <= 0) 
                throw new ArgumentException("Сумма транзакции должна быть строго больше нуля.");
            _amount = value;
        }
    }

    public Transaction(TransactionType type, decimal amount, string category, string description)
    {
        Type = type;
        Amount = amount; // Вызов валидации в свойствах
        Category = string.IsNullOrWhiteSpace(category) ? "Разное" : category;
        Description = description;
    }
}
Файл: Models/Account.cs
using System;
using System.Collections.Generic;

namespace FinTrack.Models;

public class Account
{
    // Полное скрытие внутренней коллекции от внешнего изменения
    private readonly List<Transaction> _transactions = new();

    public string Title { get; set; }
    
    // Баланс защищен инкапсуляцией — извне его изменить нельзя, только прочитать
    public decimal Balance { get; private set; } [4.4]

    public Account(string title, decimal initialBalance)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Основной счет" : title;
        Balance = initialBalance;
    }

    public void AddTransaction(Transaction transaction)
    {
        if (transaction == null) return;

        // TODO: 1. Добавить входящую транзакцию во внутренний список _transactions.
        // TODO: 2. На основе типа транзакции (Income/Expense) пересчитать текущий Balance счета.
    }

    // Безопасный возврат коллекции только для чтения
    public IReadOnlyList<Transaction> GetHistory() => _transactions.AsReadOnly();
}

Модуль 5. «Паттерны Стратегия и Фабричный метод» 
Включаем поддержку <Nullable>enable, избавляемся от жесткого наследования счетов и переводим проект на композицию со стратегиями расчета комиссий и лимитов.
Бизнес-требование. Заказчик требует добавить поддержку разных типов счетов: обычный дебетовый (нельзя уходить в минус) и кредитный (можно уходить в минус, но берется комиссия за овердрафт). Наследование классов счетов не подходит, так как тип счета должен уметь меняться на лету без создания нового объекта. Необходимо разделить сущность данных счета и алгоритм списания средств.
Задание:
1.	Интерфейс паттерна «Стратегия». Создать в папке Models интерфейс IWithdrawalStrategy. Он должен содержать строковое свойство StrategyName и метод bool TryWithdraw(ref decimal balance, decimal amount).
2.	Конкретные стратегии. Реализовать два класса стратегий:
o	StandardDebitStrategy — проверяет, что balance - amount >= 0. Если да, уменьшает баланс и возвращает true. Иначе — false.
o	CreditWithLimitStrategy — имеет жесткий лимит кредита (50 000 р.). Если баланс после списания становится отрицательным, рассчитывает и списывает дополнительную комиссию 1% от суммы операции. Если лимит превышен — возвращает false.
3.	Композиция в Account. Класс Account становится единым. Он содержит свойство IWithdrawalStrategy WithdrawalStrategy и метод ChangeStrategy(IWithdrawalStrategy newStrategy). Метод Withdraw делегирует изменение баланса текущей стратегии.
4.	Паттерн «Фабричный метод». Создать класс AccountStrategyFactory с методом CreateStrategy(string choice), который преобразует ввод пользователя из консольного меню ("1" или "2") в соответствующий объект стратегии.
5.	Интеграция в меню. Добавить в Program.cs пункт меню «Изменить тип счета», который позволяет на лету переключить стратегию у текущего кошелька.
Стартовый шаблон кода
Включается Nullable (<Nullable>enable</Nullable>).
1. Файлы папки Models/ (Контракт и заготовка стратегии)
Файл: Models/IWithdrawalStrategy.cs
namespace FinTrack.Models;

public interface IWithdrawalStrategy
{
    string StrategyName { get; }
    
    // Передача баланса по ссылке (ref) для проведения расчетов "на месте"
    bool TryWithdraw(ref decimal balance, decimal amount);
}

public class StandardDebitStrategy : IWithdrawalStrategy
{
    public string StrategyName => "Дебетовый счет (без овердрафта)";

    public bool TryWithdraw(ref decimal balance, decimal amount)
    {
        // TODO: Реализовать логику дебетового счета.
        // Проверить, достаточно ли средств (balance - amount >= 0).
        // Если да — уменьшить баланс на сумму операции и вернуть true. Иначе — false.
        return false;
    }
}

public class CreditWithLimitStrategy : IWithdrawalStrategy
{
    public string StrategyName => "Кредитный счет (Лимит 50 000 ₽, Комиссия 1%)";

    public bool TryWithdraw(ref decimal balance, decimal amount)
    {
        // TODO: Реализовать сложную финтех-логику кредитного счета.
        // 1. Посчитать баланс после списания (balance - amount).
        // 2. Если итоговый баланс уходит в минус — рассчитать комиссию 1% от суммы операции и вычесть её тоже.
        // 3. Проверить, не превысил ли новый остаток жесткий лимит в -50 000 ₽.
        // 4. Если лимит не превышен — обновить переменную balance и вернуть true, иначе — false.
        return false;
    }
}
Файл: Models/Account.cs
using System;

namespace FinTrack.Models;

public class Account
{
    public string Title { get; set; }
    public decimal Balance { get; private set; }
    public IWithdrawalStrategy WithdrawalStrategy { get; private set; }

    public Account(string title, decimal initialBalance, IWithdrawalStrategy strategy)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Новый счет" : title;
        Balance = initialBalance;
        WithdrawalStrategy = strategy;
    }

    public void ChangeStrategy(IWithdrawalStrategy newStrategy)
    {
        // TODO: Реализовать безопасную смену стратегии с проверкой на null
    }

    public bool Withdraw(decimal amount)
    {
        // TODO: Проверить, что сумма amount > 0.
        // TODO: Создать временную переменную tempBalance и скопировать туда текущий Balance.
        // TODO: Передать tempBalance по ссылке (ref) в метод TryWithdraw текущей стратегии.
        // TODO: Если стратегия вернула true — зафиксировать изменения (Balance = tempBalance) и вернуть true.
        return false;
    }
}
2. Файл папки Factories/ (Заготовка фабрики)
Файл: Factories/AccountStrategyFactory.cs
using System;
using FinTrack.Models;

namespace FinTrack.Factories;

public static class AccountStrategyFactory
{
    public static IWithdrawalStrategy CreateStrategy(string choice)
    {
        // TODO: Реализовать switch-выражение.
        // "1" -> вернуть новый StandardDebitStrategy
        // "2" -> вернуть новый CreditWithLimitStrategy
        // Любой другой ввод -> выбросить ArgumentException
        throw new NotImplementedException();
    }
}
Модуль 6. Коллекции и Generics
Бизнес-требование. Пользователю стало мало одного кошелька. Теперь у него должно быть множество различных счетов (например, «Основной», «Заначка», «Кредитка»). Программа должна уметь быстро находить счет по названию, хранить неограниченную историю транзакций в безопасном репозитории в памяти и позволять динамически выпускать банковские карты (с помощью декораторов) поверх любого счета. Для реализации универсального хранилища необходимо применить механизм обобщений (Generics).
Задания:
1.	Интерфейс-маркер (IEntity). Создать в новой папке Storage интерфейс IEntity. Он должен требовать наличие свойства Guid Id { get; }.
2.	Связка с сущностями. Наследовать класс Account от интерфейса IEntity, чтобы его можно было сохранять в репозитории.
3.	Обобщенный репозиторий (InMemoryRepository<T>). Реализовать в папке Storage обобщенный класс-репозиторий, работающий только с типами, реализующими контракт IEntity (where T : IEntity).
4.	Стандартные коллекции. Внутри репозитория использовать List<T> для хранения объектов. Реализовать методы Add (с проверкой на уникальность ID), GetById, GetAll и Remove.
5.	Словари для быстрого доступа. В классе управления меню (Program.cs) использовать Dictionary<string, Account> для моментального поиска счета по его имени без перебора циклом foreach.
6.	Паттерн Декоратор. 
o	Создать базовый декоратор AccountDecorator, унаследованный от Account 
o	Реализовать конкретный декоратор BankCardDecorator, наследника от базового декоратора. Он должен добавить к счету свойство CardNumber и метод GetMaskedNumber(), а его конструктор – принимать базовый тип Account и номер карты и выполнять проверку номера карты по алгоритму Луна (используя код с Занятия 3).
Стартовый шаблон кода
Файлы создаются в структуре проекта FinTrack. Разметка Nullable должна быть включена (<Nullable>enable</Nullable>).
1. Каркас хранилища (Папка Storage)
Файл: Storage/IEntity.cs
using System;

namespace FinTrack.Storage;

public interface IEntity
{
    Guid Id { get; }
}
Файл: Storage/InMemoryRepository.cs
using System;
using System.Collections.Generic;

namespace FinTrack.Storage;

public interface IRepository<T> where T : IEntity
{
    void Add(T item);
    T? GetById(Guid id);
    IReadOnlyList<T> GetAll();
    bool Remove(Guid id);
}

public class InMemoryRepository<T> : IRepository<T> where T : IEntity
{
    private readonly List<T> _items = new();

    public void Add(T item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));

        // TODO: Проверить с помощью метода Exists или Any, нет ли в списке _items элемента с таким же Id.
        // Если есть — выдать ArgumentException. Если нет — добавить через _items.Add(item);
    }

    public T? GetById(Guid id)
    {
        // TODO: Найти и вернуть элемент по Id (используя Find или FirstOrDefault)
        return default;
    }

    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();

    public bool Remove(Guid id)
    {
        // TODO: Найти элемент по Id и удалить его из списка _items. Вернуть true, если удаление успешно.
        return false;
    }
}
2. Обновленный класс счета (Папка Models)
Файл: Models/Account.cs
using System;
using FinTrack.Storage;

namespace FinTrack.Models;

public class Account : IEntity
{
    public Guid Id { get; init; } = Guid.NewGuid(); // Реализация интерфейса IEntity
    public string Title { get; set; }
    public decimal Balance { get; private set; }
    public IWithdrawalStrategy WithdrawalStrategy { get; private set; }

    public Account(string title, decimal initialBalance, IWithdrawalStrategy strategy)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Новый счет" : title;
        Balance = initialBalance;
        WithdrawalStrategy = strategy;
    }

    public bool Withdraw(decimal amount)
    {
        decimal tempBalance = Balance;
        if (WithdrawalStrategy.TryWithdraw(ref tempBalance, amount))
        {
            Balance = tempBalance;
            return true;
        }
        return false;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0) Balance += amount;
    }
}
3. Каркас паттерна Декоратор (Папка Models/Decorators)
Файл: Models/Decorators/AccountDecorator.cs
namespace FinTrack.Models.Decorators;

using FinTrack.Models;

public abstract class AccountDecorator : Account
{
    protected readonly Account BaseAccount;

    protected AccountDecorator(Account baseAccount) 
        : base(baseAccount.Title, baseAccount.Balance, baseAccount.WithdrawalStrategy)
    {
        BaseAccount = baseAccount;
    }
}
Файл: Models/Decorators/BankCardDecorator.cs
using System;

namespace FinTrack.Models.Decorators;

public class BankCardDecorator : AccountDecorator
{
    public string CardNumber { get; }

    public BankCardDecorator(Account baseAccount, string cardNumber) : base(baseAccount)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
            throw new ArgumentException("Номер карты не может быть пустым.");

        // TODO: Вызвать вашу реализацию алгоритма Луна из Занятия 3.
        // Если номер прошел проверку — очистить его от пробелов и сохранить в CardNumber.
        // Если не прошел — временно записать строку "INVALID-CARD"
        CardNumber = cardNumber.Replace(" ", "");
    }

    public string GetMaskedNumber()
    {
        // TODO: Используя синтаксис срезов (Index/Range) или подстроки, 
        // маскировать номер, оставив видимыми только последние 4 цифры.
        return CardNumber;
    }
}
Проверьте реализацию следующих важных элементов:
1.	Ограничение Дженерика (Generic Constraint): в файле InMemoryRepository.cs обязательно должно быть прописано where T : IEntity. Без этого репозиторий не будет типобезопасным.
2.	Композиция Декоратора: проверьте конструктор BankCardDecorator. Он должен принимать строго Account baseAccount (базовый абстрактный тип), а не конкретную реализацию. Это ключевой маркер того, что вы поняли полиморфизм: декоратор должен уметь накладываться на абсолютно любой счет (дебетовый, кредитный или инвестиционный).
Модуль 7. Исключения и управление ресурсами
Основываясь на контрактах хранения IEntity и, используя созданный в 6-м модуле репозиторий, вы усложните проект, уйдете от возврата true/false при ошибках, введете кастомные исключения и логирование в файл с помощью StreamWriter и IDisposable.
Бизнес-требование. Программа не должна «тихо» замалчивать ошибки или падать при некорректных действиях. Любые сбои (нехватка денег, неверная карта) должны обрабатываться системой, а критическая информация — записываться в защищенный файл лога.
Задания:
1.	Собственные классы ошибок. Создать в папке Diagnostics два кастомных класса исключений: InsufficientFundsException (для ошибок баланса) и InvalidCardNumberException (для ошибок алгоритма Луна).
2.	Отказ от флага bool. Переписать методы списания денег в стратегиях. Вместо возврата false при превышении лимитов выбрасывать (throw) исключение InsufficientFundsException.
3.	Строгая валидация в Декораторе. Переписать конструктор BankCardDecorator. Если номер карты не проходит алгоритм Луна, выбрасывать исключение InvalidCardNumberException.
4.	Реализация интерфейса IDisposable. Написать класс FileLogger, который открывает файл fintrack_errors.log на дозапись. Метод Dispose обязан закрывать внутренний поток StreamWriter.
5.	Безопасная точка входа. В Program.cs обернуть вызовы создания карт и списания средств в блоки try-catch. В случае ошибки выводить понятное текстовое сообщение пользователю, а саму ошибку записывать в лог через using (var logger = new FileLogger()).
Стартовый шаблон кода
Файл: Diagnostics/Exceptions.cs
using System;

namespace FinTrack.Diagnostics;

// Исключение при нехватке средств (используется в стратегиях списания)
public class InsufficientFundsException : Exception
{
    public decimal CurrentBalance { get; }
    public decimal AttemptedAmount { get; }

    public InsufficientFundsException(string accountTitle, decimal balance, decimal amount)
        : base($"Невозможно списать {amount:N2} р. со счета '{accountTitle}'. Доступно всего: {balance:N2} р.")
    {
        CurrentBalance = balance;
        AttemptedAmount = amount;
    }
}

// Исключение при провале проверки по алгоритму Луна (используется в декораторе карт)
public class InvalidCardNumberException : Exception
{
    public string InvalidNumber { get; }

    public InvalidCardNumberException(string invalidNumber)
        : base($"Номер карты '{invalidNumber}' не прошел валидацию контрольной суммы по алгоритму Луна.")
    {
        InvalidNumber = invalidNumber;
    }
}
Файл: Diagnostics/FileLogger.cs
using System;
using System.IO;

namespace FinTrack.Diagnostics;

public class FileLogger : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed;

    public FileLogger(string filePath = "fintrack_errors.log")
    {
        // Открыть текстовый файл в режиме дозаписи (append: true)
        
    }

    public void LogError(string operationContext, Exception ex)
    {
        // TODO: Проверить флаг _disposed. Если true — выйти
        // TODO: Записать в файл системную дату, контекст сбоя, имя исключения и сообщение (Message)
        
    }

    public void Dispose()
    {
        // TODO: Реализовать паттерн Dispose: проверить флаг _disposed.
        // TODO: Освободить ресурсы _writer (вызвать его Dispose) и установить флаг в true;
    }
}
Модуль 8. Паттерн «Наблюдатель» и аналитика LINQ
Бизнес-требование. Отдел маркетинга требует добавить СМС-оповещения при низком балансе. При этом код ядра (Account.cs) менять нельзя — он должен отвечать только за финансы, а не за отправку уведомлений. Также требуется модуль сложных аналитических отчетов по истории транзакций.
Задания:
1.	Событийная модель (реализация паттерна Наблюдатель):
o	Создать класс данных события TransactionEventArgs, содержащий информацию о транзакции (поскольку он событийный класс, то должен наследоваться от класса EventArgs)
o	Объявить в классе Account событие public event EventHandler<TransactionEventArgs> OnTransactionProcessed. Вызвать его при каждом успешном изменении баланса.
2.	Слабая связанность (независимые сервисы-подписчики):
o	Создать независимый статический сервис SmsAlertService с методом CheckBalanceAlert(). Если баланс счета после операции упал ниже 1000 рублей, метод выводит в консоль предупреждение красным цветом.
o	В файле Program.cs при старте приложения подписать метод сервиса на события создаваемых счетов через оператор +=.
3.	Модуль аналитики (LINQ). Создать класс AnalyticsService и реализовать методы анализа коллекций строго без использования циклов foreach:
o	Метод GetTopExpenseCategories() — возвращает топ-3 самых затратных категорий (использовать Where, GroupBy, Sum, OrderByDescending, Take).
o	Метод GetAverageExpense() — возвращает средний чек расходов (Average), учитывая защиту от деления на ноль, если расходов еще не было.
Стартовый шаблон кода
Полностью очищаем логику бизнес-методов от Console.WriteLine. Реализуем слабую связанность через C#-события (event) и выборки данных через LINQ без использования циклов foreach.
Файл: Events/TransactionEventArgs.cs
using System;

namespace FinTrack.Events;

public class TransactionEventArgs : EventArgs
{
    public decimal Amount { get; }
    public string Description { get; }
    public string Category { get; }
    public bool IsExpense { get; }

    public TransactionEventArgs(decimal amount, string category, string description, bool isExpense)
    {
        Amount = amount;
        Category = category;
        Description = description;
        IsExpense = isExpense;
    }
}
Внедрение в существующий класс Models/Account.cs
using System;
using FinTrack.Events;
using FinTrack.Diagnostics;

namespace FinTrack.Models;

public class Account : FinTrack.Storage.IEntity
{
    // ... существующие свойства (Title, Balance, Strategy) ...

    // TODO: Объявить событие OnTransactionProcessed на основе стандартного EventHandler<TransactionEventArgs>
    

    public void ProcessWithdrawal(decimal amount, string category, string description)
    {
        decimal tempBalance = Balance;
        
	// TODO: Выполнить списание через стратегию. Если сбой — выкинуть InsufficientFundsException (из Модуля 7).
       // TODO: Если успешно — вызвать событие OnTransactionProcessed, передав аргументы транзакции.
        return false;
    }
}
Файл: Services/AnalyticsService.cs
using System.Collections.Generic;
using System.Linq;
using FinTrack.Models;

namespace FinTrack.Services;

public class AnalyticsService
{
    public Dictionary<string, decimal> GetTopExpenseCategories(IEnumerable<Transaction> transactions, int topCount = 3)
    {
       // TODO: Написать LINQ-цепочку: Where (фильтр расходов) -> GroupBy (по категориям) 
       // -> OrderByDescending (по сумме группы) -> Take (ограничение количества) -> ToDictionary. return null!;
    }

    public decimal GetAverageExpense(IEnumerable<Transaction> transactions)
    {
        // TODO: Вернуть средний чек расходов через LINQ-метод Average (проверить на пустоту выборки!)
        
        return expenses.Any() ? expenses.Average(t => t.Amount) : 0m;
    }
}
Модуль 9. Полиморфная JSON-сериализация
Бизнес-требование. Пользователь не должен терять данные кошелька при закрытии программы. Все счета, их балансы и типы комиссий (стратегии) должны сохраняться в файл и автоматически восстанавливаться при следующем запуске.
Задания:
1.	Полиморфная разметка. Защитить интерфейс IWithdrawalStrategy от потери типов данных. Разметить его атрибутами [JsonPolymorphic] и [JsonDerivedType], указав строковые текстовые маркеры для дебетовой и кредитной стратегий.
2.	Класс работы с файлами. Создать класс JsonStorageService, инкапсулирующий методы SaveAccounts и LoadAccounts.
3.	Сохранение состояния. Использовать System.Text.Json со свойством WriteIndented = true для записи структурированного JSON-файла wallet_database.json.
4.	Интеграция в жизненный цикл. При старте программы в Main вызывать автоматическую загрузку данных из файла. Если файл пуст или отсутствует — создавать дефолтный пустой кошелек. При выборе пункта меню «Выход» автоматически перезаписывать файл актуальными данными.
Стартовый шаблон кода
Сохранение данных в JSON без потери типов стратегий списания (кредитная/дебетовая) при помощи полиморфной разметки .NET.
Файл: Models/IWithdrawalStrategy.cs
using System.Text.Json.Serialization;

namespace FinTrack.Models;

// Настройка полиморфного JSON для сохранения интерфейсов стратегий
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$strategyType")]
[JsonDerivedType(typeof(StandardDebitStrategy), typeDiscriminator: "debit")]
[JsonDerivedType(typeof(CreditWithLimitStrategy), typeDiscriminator: "credit")]
public interface IWithdrawalStrategy
{
    string StrategyName { get; }
    bool TryWithdraw(ref decimal balance, decimal amount);
}
Файл: Services/JsonStorageService.cs
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using FinTrack.Models;

namespace FinTrack.Services;

public class JsonStorageService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public JsonStorageService(string filePath = "wallet_database.json")
    {
        _filePath = filePath;
        _options = new JsonSerializerOptions { WriteIndented = true }; // Читаемый JSON
    }

    public void SaveWalletState(IEnumerable<Account> accounts)
    {
        // TODO: Настроить JsonSerializerOptions (включить WriteIndented для красивых отступов). 
        // TODO: Сериализовать коллекцию счетов в JSON-строку. // TODO: Записать строку в файл через File.WriteAllText.
    }

    public List<Account> LoadWalletState()
    {
        // TODO: Проверить, существует ли файл (File.Exists). Если нет — вернуть пустой List<Account>. 
        // TODO: Считать JSON-строку из файла. 
       // TODO: Десериализовать строку в List<Account> и вернуть его. Защитить от возврата null.;
    }
}
Модуль 10. Асинхронность и работа с сетью
Бизнес-требование. Пользователь может создавать счета в разных валютах (USD, EUR, RUB). Программа должна уметь выводить общий баланс всех счетов в пересчете на рубли, запрашивая актуальные официальные котировки с серверов Центрального Банка РФ в реальном времени, не замораживая интерфейс консоли.
Задания:
1.	Мультивалютность. Добавить в класс Account строковое свойство Currency.
2.	Асинхронный сетевой сервис. Создать класс CurrencyRateService, принимающий в конструкторе HttpClient.
3.	Парсинг сетевого ответа. Реализовать асинхронный метод Task<decimal> GetRateToRubAsync(string currencyCode, CancellationToken ct). Метод должен отправлять неблокирующий запрос к API ЦБ РФ (https://cbr-xml-daily.ru) и извлекать курс целевой валюты с помощью JsonDocument без создания лишних промежуточных классов-мапперов.
4.	Защита по таймауту: В главном меню при вызове расчета капитала обернуть сетевой метод в CancellationTokenSource с ограничением времени ожидания сети до 5 секунд]. Написать catch для обработки сбоев связи, подставляя в таком случае фиксированный резервный курс (например, 95 рублей за доллар).
Стартовый шаблон кода
Асинхронная подгрузка курсов валют через HttpClient с поддержкой CancellationToken для неблокирующей работы консоли.
Файл: Services/CurrencyRateService.cs
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FinTrack.Services;

public class CurrencyRateService
{
    private readonly HttpClient _httpClient;
    private const string DailyCbrUrl = "https://cbr-xml-daily.ru";

    public CurrencyRateService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    /// <summary>
    /// Асинхронно запрашивает курс переданной валюты к рублю с серверов ЦБ РФ
    /// </summary>
    public async Task<decimal> GetRateToRubAsync(string currencyCode, CancellationToken cancellationToken = default)
    {
        // TODO: Если передан код "RUB" — немедленно вернуть 1.0m.
        // TODO: Выполнить асинхронный GET-запрос через _httpClient.GetAsync с поддержкой токена отмены.
        // TODO: Вызвать EnsureSuccessStatusCode для проверки успешности ответа сервера.
        // TODO: Асинхронно прочитать тело ответа как строку (ReadAsStringAsync).
        
       // Реализовано: Распарсить строку через JsonDocument.Parse и извлечь узел ["Valute"][currencyCode]["Value"].
        decimal rate = targetCurrencyNode.GetProperty("Value").GetDecimal();
        return rate;
    }
}
Справочная информация
Подготовка рабочего места к курсу C# 
Шаг 1. Установка среды разработки (IDE) и .NET SDK
Для комфортной работы понадобится современный редактор кода и сама платформа .NET. Выберите один из двух вариантов:
Вариант А: Visual Studio 2022 / 2026 Community (Рекомендуется для Windows)
1.	Скачайте бесплатную версию Community с официального сайта Microsoft (://microsoft.com).
2.	Запустите установщик (Visual Studio Installer).
3.	В списке рабочих нагрузок (Workloads) обязательно поставьте галочку напротив пункта «Разработка классических приложений .NET» (.NET desktop development) — этого хватит для создания консольных программ и установки актуального .NET SDK.
4.	Нажмите «Установить» и дождитесь завершения загрузки.
Вариант Б: JetBrains Rider или VS Code (Для macOS, Linux или Windows)
•	Если выбираете JetBrains Rider: скачайте с сайта JetBrains (есть бесплатная лицензия для некоммерческого использования и обучения). Дополнительно скачайте и установите .NET 8.0 SDK (или новее) с сайта ://microsoft.com.
•	Если выбираете VS Code: установите сам редактор, добавьте в него расширение C# Dev Kit и отдельно установите .NET 8.0 SDK.
Шаг 2. Установка и первичная настройка Git
Git понадобится для сохранения истории ваших изменений и удобной проверки домашних заданий преподавателем.
1.	Скачайте и установите Git с официального сайта git-scm.com (при установке в Windows можно нажимать «Next» на всех экранах, оставляя настройки по умолчанию).
2.	Зарегистрируйтесь на GitHub (github.com), если у вас еще нет аккаунта. Запомните ваш логин и email.
3.	Представьтесь системе Git. Откройте терминал (в Windows: нажмите Win + R, введите cmd и нажмите Enter) и выполните две команды, подставив свои данные (на латинице):
bash
git config --global user.name "Ivan Ivanov"
git config --global user.email "ivanov@example.com"
Email должен совпадать с тем, который вы указали при регистрации на GitHub.
Шаг 3. Создание первого проекта и репозитория
Проверьте, что всё работает корректно:
1.	Откройте Visual Studio -> выберите Создание проекта (Create a new project).
2.	В поиске шаблонов введите Console App (Консольное приложение) с языком C# и нажмите «Далее».
3.	Назовите проект FinTrack, выберите удобную папку на диске (желательно, чтобы в пути не было русских букв и пробелов, например: C:\Projects\FinTrack).
4.	На экране дополнительной информации выберите платформу .NET 8.0 (или новее) и поставьте галочку «Не использовать операторы верхнего уровня» (Do not use top-level statements) — так структура программы сразу будет классической с методом Main.
5.	Нажмите «Создать» и запустите программу зеленой кнопкой со стрелкой (или клавишей F5). Если в черном окне консоли появилась надпись Hello, World! — среда настроена верно!
Шпаргалка по базовым командам Git
Вы можете работать с Git прямо через встроенное меню в Visual Studio (вкладка «Изменения Git» / Git Changes) или через терминал в папке проекта. 
Вот главные команды:
•	Создать репозиторий и исключить лишние файлы .NET (делается 1 раз в начале проекта):
bash
git init
dotnet new gitignore
Вторая команда критически важна: она создает файл .gitignore, чтобы в репозиторий не попадали тяжелые системные папки bin и obj.
•	Посмотреть, какие файлы изменены:
bash
git status
•	Сохранить текущую версию работы (сделать коммит):
bash
git add .
git commit -m "Модуль 1: реализован калькулятор операций"
•	Отправить код на GitHub (после привязки удаленного репозитория):
bash
git push
Частые проблемы при установке и их решение
•	В консоли вместо русских букв отображаются знаки вопроса (???). Мы решим это на первом занятии одной строчкой кода (Console.OutputEncoding = System.Text.Encoding.UTF8;), ничего переустанавливать не нужно.
•	Команда git не распознается в терминале. Перезагрузите компьютер после установки Git, чтобы обновились системные пути Windows.
Работа с GitHub через интерфейс Visual Studio (Без консоли)
Visual Studio умеет сама создавать репозиторий, генерировать правильный .gitignore для .NET и отправлять код на GitHub.
Шаг 1. Подключение аккаунта GitHub к Visual Studio (делается 1 раз)
1.	Откройте Visual Studio и ваш проект FinTrack.
2.	В верхнем меню нажмите Git -> Создать репозиторий Git... (Create Git Repository...).
3.	В открывшемся окне в разделе Отправка в новый удаленный репозиторий выберите слева вкладку GitHub.
4.	Нажмите кнопку Войти (Sign in) рядом с полем учетной записи.
5.	Откроется окно браузера — введите логин и пароль от вашего GitHub и нажмите зеленую кнопку Authorize Visual Studio. После этого браузер можно закрыть, в Visual Studio подтянется ваш профиль.
Шаг 2. Публикация проекта на GitHub (делается 1 раз в начале курса)
1.	В том же окне создания репозитория проверьте настройки:
o	Имя репозитория (Repository name): оставьте FinTrack.
o	Частный репозиторий (Private repository): снимите эту галочку, если хотите, чтобы преподаватель мог открыть ваш код по прямой ссылке без добавления в соавторы (либо оставьте галочку и добавьте GitHub-аккаунт преподавателя в разделе Settings -> Collaborators на сайте GitHub).
o	Шаблон .gitignore: убедитесь, что автоматически выбрано VisualStudio (это защитит репозиторий от мусорных папок bin и obj).
2.	Нажмите кнопку Создать и отправить (Create and Push).
3.	Ваш проект появился на сайте GitHub. Ссылку из адресной строки браузера (https://github.com) можно сразу отправить преподавателю.
Шаг 3. Как сохранять и сдавать домашнее задание после каждого занятия
После того как вы дописали код нового модуля и проверили, что программа запускается без ошибок:
1.	Найдите справа (рядом с «Обозревателем решений» / Solution Explorer) вкладку Изменения Git (Git Changes). Если её не видно, откройте через верхнее меню: Вид (View) -> Изменения Git (Git Changes).
2.	В поле Введите сообщение (Enter a message) напишите понятный комментарий, например: Модуль 2: добавлено меню и журнал операций.
3.	Нажмите на стрелочку рядом с кнопкой Зафиксировать все (Commit All) и выберите Зафиксировать все и отправить (Commit All and Push).
4.	Дождитесь надписи внизу «Успешно отправлено» (Successfully pushed).
Теперь ваш обновленный код виден преподавателю по той же самой ссылке на GitHub.
Добавление нового проекта
Чтобы добавить в существующий репозиторий второй проект, нужно просто создать его внутри того же Решения (Solution) через интерфейс Visual Studio и отправить изменения на GitHub.
Шаг 1. Добавление нового проекта в текущее решение
В Visual Studio один репозиторий обычно соответствует одному файлу решения (.sln), внутри которого может находиться сколько угодно проектов (например, основной проект FinTrack и проект для разминочных задач WarmupTasks).
•	Откройте обозреватель: Нажмите на вкладку Обозреватель решений (Solution Explorer) справа.
•	Вызовите меню решения: Кликните правой кнопкой мыши по самой верхней строчке — Решение «FinTrack» (Solution 'FinTrack') (именно по решению, а не по проекту под ним).
•	Создайте проект: Выберите Добавить (Add) -> Создать проект... (New Project...).
•	Настройте шаблон: Выберите шаблон Консольное приложение (Console App) на C#, задайте понятное имя (например, Module01_Warmup), выберите .NET 8.0 и нажмите Создать (Create).
Шаг 2. Переключение между проектами при запуске
Когда в решении два проекта, Visual Studio запускает тот, который выделен жирным шрифтом.
•	Назначьте запускаемый проект: Кликните правой кнопкой мыши по нужному проекту в Обозревателе решений (например, по Module01_Warmup).
•	Выберите команду: Нажмите Назначить в качестве запускаемого проекта (Set as Startup Project).
•	Запустите код: Нажмите F5 или зеленую кнопку запуска сверху.
Шаг 3. Отправка второго проекта на GitHub
Так как папка нового проекта создалась внутри общей папки решения, Git автоматически увидит все новые файлы.
•	Откройте вкладку Git: Перейдите во вкладку Изменения Git (Git Changes) справа.
•	Проверьте список файлов: Вы увидите файлы нового проекта (.csproj, Program.cs и обновленный файл .sln).
•	Сделайте коммит и отправку: Введите сообщение (например, Добавлен проект с разминочными задачами), нажмите на стрелку у кнопки фиксации и выберите Зафиксировать все и отправить (Commit All and Push).
Работа с приватным репозиторием GitHub
На время обучения можно использовать приватные репозитории, чтобы ваш рабочий код и черновики были видны только вам и преподавателю.
Шаг 1. Создание приватного репозитория из Visual Studio
1.	Откройте ваш проект FinTrack в Visual Studio.
2.	В верхнем меню нажмите Git -> Создать репозиторий Git... (Create Git Repository...).
3.	В разделе Отправка в новый удаленный репозиторий выберите слева GitHub (если еще не вошли в аккаунт, нажмите Войти и авторизуйтесь через браузер).
4.	Проверьте настройки создания:
o	Имя репозитория: FinTrack.
o	Частный репозиторий (Private repository): убедитесь, что галочка стоит.
o	Шаблон .gitignore: выбрано VisualStudio.
5.	Нажмите кнопку Создать и отправить (Create and Push).
Шаг 2. Предоставление доступа преподавателю (обязательно)
Так как репозиторий закрыт от посторонних, преподаватель не сможет открыть его по ссылке без приглашения.
1.	Откройте сайт github.com в браузере, войдите в свой профиль и откройте созданный репозиторий FinTrack.
2.	В верхнем меню репозитория перейдите во вкладку Settings (Настройки, иконка шестеренки).
3.	В левом боковом меню в разделе Access нажмите Collaborators (Соавторы). (GitHub может попросить заново ввести пароль или код подтверждения).
4.	Нажмите зеленую кнопку Add people (Добавить людей).
5.	В строке поиска введите логин преподавателя: nikitaOsipof, выберите его из списка и нажмите Add ... to this repository.
6.	Скопируйте ссылку на ваш репозиторий из адресной строки браузера (https://github.com) и отправьте ее преподавателю.
Шаг 3. Ежедневная отправка домашних заданий
После настройки доступа процесс сдачи заданий ничем не отличается от работы с обычным репозиторием:
1.	Допишите код нового модуля в Visual Studio и проверьте, что программа запускается.
2.	Откройте вкладку Изменения Git (Git Changes) справа.
3.	Введите понятное сообщение коммита (например: Модуль 4: добавлены классы Wallet и Transaction).
4.	Нажмите на стрелочку рядом с кнопкой фиксации и выберите Зафиксировать все и отправить (Commit All and Push).
Шаг 4. Открытие репозитория для портфолио (после курса)
Когда итоговый проект сдан и защищен, вы можете сделать репозиторий публичным, чтобы показывать его в резюме:
1.	Зайдите в свой репозиторий на github.com -> вкладка Settings.
2.	Пролистайте страницу настроек в самый низ до красной рамки Danger Zone (Опасная зона).
3.	Напротив пункта Change repository visibility нажмите кнопку Change visibility -> выберите Make public.
4.	Подтвердите действие, введя название вашего репозитория во всплывающем окне.

