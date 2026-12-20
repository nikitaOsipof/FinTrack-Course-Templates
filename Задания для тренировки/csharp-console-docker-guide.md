# Методическое руководство: Упаковка и развертывание консольного приложения на C# в Docker-контейнере

## Цель работы
Научиться устанавливать и настраивать среду контейнеризации Docker, адаптировать консольное приложение на платформе .NET для работы в контейнерной среде Linux, использовать встроенные инструменты поддержки контейнеров в Visual Studio для генерации `Dockerfile`, отладки по `F5` и сборки финальных релизных образов (`Release` / `Build Docker Image`), настраивать чтение конфигурации через переменные окружения и монтируемые тома (Volumes), а также передавать готовые Docker-образы заказчику и разворачивать их на стороне клиента.

---

## Подготовка рабочего окружения

Для выполнения работы потребуются **Visual Studio 2022** (с рабочей нагрузкой *Разработка классических приложений .NET* или *Разработка ASP.NET и веб-приложений*) и установленная система контейнеризации **Docker**.

### Шаг 1. Проверка и включение аппаратной виртуализации (для Windows)
Для работы Docker Desktop на Windows требуется поддержка аппаратной виртуализации процессора (`VT-x` для Intel или `AMD-V` / `SVM` для AMD).

1. **Быстрая проверка в Windows (без перезагрузки):**
   * Откройте **Диспетчер задач** (`Ctrl + Shift + Esc`).
   * Перейдите на вкладку **Производительность** (Performance) и выберите раздел **ЦП** (CPU).
   * В правом нижнем углу окна найдите строку **Виртуализация** (Virtualization):
     * Если указано **Включено** (Enabled) — переходите сразу к **Шагу 2**.
     * Если указано **Отключено** (Disabled) — выполните включение в BIOS/UEFI по инструкции ниже.

2. **Включение виртуализации в BIOS / UEFI:**
   * **Войдите в BIOS/UEFI:** перезагрузите компьютер и сразу же (до появления логотипа Windows) многократно нажимайте клавишу входа в BIOS — обычно это **`Del`** или **`F2`** (на ноутбуках HP/Lenovo также бывают **`F10`**, **`F1`** или кнопка *Novo*).
     *(Альтернативный способ из Windows: **Пуск** → **Параметры** → **Система** → **Восстановление** → **Перезагрузить сейчас** рядом с «Особые варианты загрузки» → **Поиск и устранение неисправностей** → **Дополнительные параметры** → **Параметры встроенного ПО UEFI** → **Перезагрузить**).*
   * **Найдите нужный параметр:** перейдите в раздел **Advanced** (Дополнительно), **CPU Configuration** (Настройка процессора) или **Security** (Безопасность) и переключите в состояние **`Enabled`** (Включено):
     * Для процессоров **Intel**: `Intel Virtualization Technology`, `Intel VT-x` или `Virtualization Extensions`.
     * Для процессоров **AMD**: `SVM Mode` (Secure Virtual Machine) или `AMD-V`.
   * **Сохраните настройки и выйдите:** нажмите **`F10`** (Save & Exit) и подтвердите сохранение (**Yes**).

### Шаг 2. Установка Docker
Если Docker ещё не установлен на вашем компьютере, выполните установку в соответствии с вашей операционной системой:

* **Установка Docker Desktop на Windows (рекомендуемый способ):**
  1. Скачайте официальный установщик **Docker Desktop for Windows** с сайта `https://www.docker.com/products/docker-desktop/` (выберите версию *AMD64* для стандартных процессоров Intel/AMD).
  2. Запустите скачанный файл `Docker Desktop Installer.exe`. На первом экране оставьте включенной галочку **Use WSL 2 instead of Hyper-V** (рекомендуемый движок подсистемы Linux для Windows) и нажмите **Ok**.
  3. После завершения установки нажмите **Close and restart** для перезагрузки компьютера.
  4. *(Если при первом запуске Docker Desktop попросит обновить ядро WSL 2)*: откройте PowerShell от имени администратора, выполните команду `wsl --update` и перезапустите Docker Desktop.

* **Установка Docker Desktop на macOS:**
  1. Скачайте установщик `Docker.dmg` с официального сайта `https://www.docker.com/products/docker-desktop/` (выберите *Apple Silicon* для процессоров M1/M2/M3/M4 или *Intel Chip* для процессоров Intel).
  2. Откройте `Docker.dmg` и перетащите значок **Docker** в папку **Applications (Программы)**.

* **Установка Docker Engine на Linux (Ubuntu / Debian):**
  1. Выполните в терминале установку пакетов:
     ```bash
     sudo apt update
     sudo apt install -y docker.io docker-compose-v2
     ```
  2. Добавьте текущего пользователя в группу `docker`, чтобы запускать команды без `sudo` (после выполнения перезайдите в систему):
     ```bash
     sudo usermod -aG docker $USER
     ```

### Шаг 3. Запуск и проверка режима работы Docker
После установки необходимо убедиться, что фоновая служба (демон) Docker запущена и настроена на работу с Linux-контейнерами:

* **На Windows:**
  1. Запустите приложение **Docker Desktop** через меню «Пуск» и дождитесь, пока в левом нижнем углу окна статус станет зеленым (`Engine running`), а значок кита в системном трее (возле часов) перестанет анимироваться.
  2. Проверьте режим контейнеров: нажмите правой кнопкой мыши на значок кита в трее. Если в меню есть пункт **Switch to Windows containers...** — значит, нужный режим **Linux containers** уже активен (ничего нажимать не нужно). Если же там написано **Switch to Linux containers...** — нажмите на этот пункт и подтвердите переключение.
* **На macOS:**
  1. Запустите **Docker Desktop** из папки «Программы» (Applications) и дождитесь появления значка кита в верхней строке меню (режим Linux-контейнеров там используется всегда и не требует переключения).
* **На Linux (Ubuntu/Debian и др.):
  1. Убедитесь, что фоновая служба Docker запущена, выполнив в терминале:
     ```bash
     sudo systemctl status docker
     ```
     *(Если служба остановлена, запустите её командой `sudo systemctl start docker`).*

### Шаг 4. Проверка работоспособности через терминал (для всех ОС)
1. Откройте терминал (PowerShell, CMD или встроенный терминал Visual Studio по нажатию `Ctrl + ~`).
2. Выполните две проверочные команды:
   ```bash
   docker --version
   docker info
   ```
3. Убедитесь, что первая команда выводит номер версии (например, `Docker version 27.x.x`), а вторая выполняется без ошибок вида *«error during connect»* / *«Cannot connect to the Docker daemon»* и в строке `OSType` указано `linux`.

---

## Этап 1. Адаптация консольного приложения для работы в Docker

Контейнерная среда имеет три ключевых отличия от запуска программы на обычном ПК:
1. **Отсутствие интерактивного ввода:** в фоновом контейнере нет клавиатуры. Вызов `Console.ReadKey()` или `Console.ReadLine()` приведет к немедленному исключению `InvalidOperationException` или зависанию процесса.
2. **Эфемерность файловой системы:** любые файлы, записанные внутрь контейнера без подключения внешнего тома (`Volume`), безвозвратно исчезают при удалении или обновлении контейнера.
3. **Настройка через переменные окружения (Environment Variables):** в Docker принято передавать параметры подключения и путь к монтируемой папке через флаги `-e` (или `docker-compose.yml`).

### 1.1. Создание проекта (или открытие существующего)
1. Откройте ваш рабочий консольный проект на C# либо создайте новый проект типа **Консольное приложение (Console App)** (например, с именем `WorkerConsoleApp`).
   * **Нужно ли ставить флажок «Включить поддержку контейнеров» (Enable container support) при создании проекта?** Ставить его необязательно. Если поставить флажок сразу (и выбрать тип ОС **Linux**), Visual Studio сгенерирует `Dockerfile` на этапе создания проекта. Если создать обычный проект без флажка, поддержку Docker можно в любой момент добавить через контекстное меню проекта (см. Этап 2) с абсолютно идентичным результатом.
2. Установите через **NuGet** пакеты для работы с конфигурацией и переменными окружения:
   * `Microsoft.Extensions.Configuration`
   * `Microsoft.Extensions.Configuration.Json`
   * `Microsoft.Extensions.Configuration.EnvironmentVariables`

### 1.2. Адаптация кода приложения перед контейнеризацией
* **Если у вас уже есть готовый рабочий проект:** удалять основной код не нужно. Добавьте блок инициализации конфигурации (с поддержкой JSON-файла и переменных окружения) и обработку сигналов завершения контейнера (`SIGTERM` / `Ctrl+C`) **в самое начало точки входа в программу** (`Program.cs` — в начало файла при использовании операторов верхнего уровня, либо в начало метода `static void Main(string[] args)` при классической структуре класса `Program`). Удалите из кода вызовы `Console.ReadKey()` / `Console.ReadLine()`, блокирующие завершение программы.
* **Если вы выполняете задание на новом пустом проекте:** замените содержимое `Program.cs` следующим эталонным шаблоном:

```csharp
using Microsoft.Extensions.Configuration;

// При классической структуре (без top-level statements) перенесите код ниже
// в самое начало метода: static void Main(string[] args)

// === БЛОК ИНИЦИАЛИЗАЦИИ ДЛЯ DOCKER (вставить в начало Program.cs / Main) ===

// 1. Настройка корректного завершения работы при остановке контейнера (docker stop)
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (sender, eventArgs) =>
{
    Console.WriteLine("[INFO] Получен сигнал остановки (SIGINT). Завершаем работу...");
    eventArgs.Cancel = true;
    cts.Cancel();
};
AppDomain.CurrentDomain.ProcessExit += (sender, eventArgs) =>
{
    Console.WriteLine("[INFO] Контейнер завершает процесс (SIGTERM).");
    cts.Cancel();
};

// 2. Загрузка конфигурации: сначала appsettings.json, поверх него — переменные окружения Docker
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
    .AddEnvironmentVariables() // Переменные вида ServiceSettings__EndpointUrl переопределят JSON
    .Build();

// 3. Подготовка каталога для данных/логов (переменная DATA_DIR обеспечивает единый путь в Debug и Release)
string dataFolder = configuration["DATA_DIR"]
                    ?? Path.Combine(AppContext.BaseDirectory, "data");
Directory.CreateDirectory(dataFolder);

// === КОНЕЦ БЛОКА ИНИЦИАЛИЗАЦИИ ===

string endpointUrl = configuration["ServiceSettings:EndpointUrl"] ?? "https://api.example.com/v1/ping";
int intervalSeconds = configuration.GetValue<int?>("ServiceSettings:IntervalSeconds") ?? 5;

Console.WriteLine("=== WorkerConsoleApp запущен в Docker-контейнере ===");
Console.WriteLine($"ОС контейнера: {Environment.OSVersion}");
Console.WriteLine($"Целевой URL: {endpointUrl}");
Console.WriteLine($"Интервал опроса: {intervalSeconds} сек.");
Console.WriteLine($"Директория данных: {dataFolder}
");

// Основной рабочий цикл фоновой консольной утилиты
int iteration = 1;
while (!cts.Token.IsCancellationRequested)
{
    string logLine = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC] Итерация #{iteration}: проверка {endpointUrl} — OK";
    Console.WriteLine(logLine);

    // Сохраняем лог в примонтированную папку data
    string logFile = Path.Combine(dataFolder, "worker.log");
    await File.AppendAllTextAsync(logFile, logLine + Environment.NewLine, cts.Token);

    iteration++;
    try
    {
        await Task.Delay(TimeSpan.FromSeconds(intervalSeconds), cts.Token);
    }
    catch (TaskCanceledException)
    {
        break;
    }
}

Console.WriteLine("Приложение корректно завершило работу.");
```

### 1.3. Добавление файла конфигурации `appsettings.json`
1. Добавьте в корень проекта файл `appsettings.json` со следующим содержимым:
```json
{
  "ServiceSettings": {
    "EndpointUrl": "https://api.example.com/v1/ping",
    "IntervalSeconds": 5
  }
}
```
2. В свойствах файла (`Alt + Enter`) установите **Копировать в выходной каталог** → **Копировать, если новее**.

---

## Этап 2. Поддержка контейнеров в Visual Studio: отладка по `F5` и сборка боевого образа

В Visual Studio встроены **Инструменты контейнеров (Container Tools)**, которые позволяют генерировать `Dockerfile` в два клика, выполнять пошаговую отладку кода прямо внутри Linux-контейнера и собирать готовый релизный образ без ручного ввода `docker build`.

> **Обязательное условие перед началом работы:** в самой Visual Studio нет встроенного движка контейнеров — её инструменты работают лишь как оболочка, передающая команды локальному **Docker Desktop** (или Docker Engine). Сгенерировать `Dockerfile` можно и без него, но для запуска, сборки образа и отладки по `F5` **Docker Desktop должен быть заранее установлен и запущен** (значок кита в трее активен, статус `Engine running`). В противном случае студия выдаст ошибку *«Docker Desktop is not running»*.

### 2.1. Простой пример: отладка консольного приложения внутри Linux-контейнера
Рассмотрим работу инструментов контейнеров на простом примере консольной утилиты `OrderChecker`, которая проверяет операционную систему, читает переменную окружения и записывает файл в примонтированную папку:

#### Шаг 1. Код тестового приложения (`Program.cs`)
```csharp
namespace OrderChecker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Запущено в ОС: {Environment.OSVersion}");

            string? envMode = Environment.GetEnvironmentVariable("APP_MODE") ?? "Default";
            Console.WriteLine($"Режим работы: {envMode}");

            string dataDir = Environment.GetEnvironmentVariable("DATA_DIR")
                             ?? Path.Combine(AppContext.BaseDirectory, "data");

            Directory.CreateDirectory(dataDir);
            string logPath = Path.Combine(dataDir, "test.txt");
            File.WriteAllText(logPath, "Проверка записи в Linux-контейнере");

            Console.WriteLine($"Файл успешно записан по пути: {logPath}");
        }
    }
}
```

#### Шаг 2. Добавление поддержки Docker в два клика
1. В **Обозревателе решений** (Solution Explorer) нажмите правой кнопкой мыши на проект → **Добавить (Add)** → **Поддержка Docker (Docker Support...)**.
2. В окне выбора целевой ОС выберите **Linux** и нажмите **ОК**.
3. **Что происходит автоматически:**
   * В проекте появляется готовый многоэтапный `Dockerfile` и `.dockerignore`.
   * Подключается пакет `Microsoft.VisualStudio.Azure.Containers.Tools.Targets`.
   * На верхней панели инструментов Visual Studio зеленая кнопка запуска с именем проекта автоматически меняется на **Docker** (с иконкой кита).

#### Шаг 3. Передача переменных окружения и папок для отладки
Чтобы протестировать программу с нужными параметрами (передать `APP_MODE=Production`, путь `DATA_DIR=/app/data` и примонтировать папку `C:\Temp\docker_data` в `/app/data`):
1. Нажмите стрелочку рядом с кнопкой запуска **Docker** на верхней панели → **Параметры отладки Docker (Container (Dockerfile) Run Configuration)** (или откройте свойства проекта).
2. В поле **Аргументы запуска контейнера (`DockerfileRunArguments`)** впишите стандартные флаги Docker:
   ```text
   -e APP_MODE=Production -e DATA_DIR=/app/data -v "C:\Temp\docker_data:/app/data"
   ```

#### Шаг 4. Пошаговая отладка внутри Linux по `F5`
1. Поставьте красную точку останова (**Breakpoint**, клавиша `F9`) на строчке `Console.WriteLine($"Режим работы: {envMode}");`.
2. Нажмите **`F5`** (кнопка **Docker**).
3. **Что происходит под капотом:**
   * Visual Studio запускает контейнер на базе Linux, пробрасывает внутрь консольный отладчик .NET (`vsdbg`) и останавливает выполнение программы на точке останова.
   * Наведя курсор на переменную `envMode`, можно увидеть значение `"Production"`, а `Environment.OSVersion` покажет `Unix ...` (Linux), хотя разработка ведется в Windows.
   * При нажатии `F10` (шаг с обходом) программа создаст файл `/app/data/test.txt`, который мгновенно появится на диске в `C:\Temp\docker_data	est.txt`.

#### Шаг 5. Просмотр состояния через окно «Контейнеры»
Пока программа стоит на паузе или работает, откройте **Вид (View)** → **Другие окна (Other Windows)** → **Контейнеры (Containers)**. В этом окне прямо внутри IDE доступны вкладки:
* **Среда (Environment):** список всех переменных окружения внутри контейнера.
* **Журналы (Logs):** вывод `Console.WriteLine` в реальном времени.
* **Файлы (Files):** дерево папок внутри работающего Linux-контейнера — можно раскрыть `/app/data`, найти `test.txt` и открыть его двойным кликом.

### 2.2. Сборка полноценного боевого образа прямо из Visual Studio (`Release` / `Build Docker Image`)
При отладке по `F5` в конфигурации `Debug` Visual Studio использует режим ускоренного запуска (**Fast Mode**): она не собирает финальный образ, а монтирует локальную папку проекта в `/app` и запускает бинарный файл из `/app/bin/Debug/net8.0/` (из-за чего `AppContext.BaseDirectory` указывает на `/app/bin/Debug/...`, а временный отладочный образ нельзя передать клиенту).

Чтобы собрать полноценный релизный образ, готовый к отправке заказчику, прямо в Visual Studio (без ручного ввода `docker build`), воспользуйтесь одним из двух способов:

1. **Через переключение конфигурации в `Release`:**
   * На верхней панели инструментов Visual Studio переключите выпадающий список конфигураций с `Debug` на **`Release`**.
   * Нажмите **`Ctrl + F5`** (Запуск без отладки). Visual Studio отключит `Fast Mode`, прогонит все этапы многоэтапного `Dockerfile` и создаст в локальном хранилище Docker полноценный образ с именем проекта в нижнем регистре и тегом `:latest` (например, `orderchecker:latest`).
2. **Через контекстное меню `Dockerfile` (без запуска контейнера):**
   * В **Обозревателе решений** нажмите правой кнопкой мыши на файл **`Dockerfile`** → **Собрать образ Docker (Build Docker Image)**.
   * Visual Studio выполнит многоэтапную сборку в режиме `Release` и сохранит готовый образ с тегом `:latest` в локальный Docker.

*(Примечание: перед выгрузкой образа в `.tar` для клиента рекомендуется присвоить ему явный номер версии вместо `:latest` с помощью команды `docker tag orderchecker:latest orderchecker:1.0.0`).*

### 2.3. Эталонный многоэтапный `Dockerfile` (Multi-stage build)
Чтобы итоговый образ для клиента весил около 80–110 МБ вместо 800+ МБ и не содержал исходного кода, используется многоэтапная сборка (`sdk:8.0` для компиляции → `runtime:8.0` для запуска). При необходимости замените содержимое `Dockerfile` следующим эталонным вариантом (если запуск `docker build` выполняется из папки с `.csproj`):

```dockerfile
# Этап 1: Сборка и публикация приложения (используем полный SDK)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копируем файл проекта и восстанавливаем NuGet-пакеты (кэшируемый слой)
COPY ["WorkerConsoleApp.csproj", "./"]
RUN dotnet restore "WorkerConsoleApp.csproj"

# Копируем остальной исходный код и выполняем публикацию в Release
COPY . .
RUN dotnet publish "WorkerConsoleApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Этап 2: Финальный легкий образ для запуска (только Runtime без SDK и исходников)
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app

# Создаем папку для монтирования тома и переключаемся на непривилегированного пользователя (безопасность)
RUN mkdir -p /app/data && chown -R app:app /app
USER app

# Копируем только готовые файлы из этапа сборки
COPY --from=build /app/publish .

# Точка входа при запуске контейнера
ENTRYPOINT ["dotnet", "WorkerConsoleApp.dll"]
```

### 2.4. Проверка файла `.dockerignore`
Убедитесь, что рядом с `Dockerfile` находится файл `.dockerignore`, исключающий локальные артефакты сборки:
```text
**/bin
**/obj
**/.vs
**/.git
**/*.user
```

---

## Этап 3. Сборка, запуск и тестирование контейнера через CLI

Если сборка выполняется вне Visual Studio (например, на сервере или в CI/CD), используйте стандартные команды Docker в терминале (`Ctrl + ~`).

### 3.1. Сборка Docker-образа через терминал
Выполните команду сборки из папки с `Dockerfile` с присвоением имени и тега версии (`1.0.0`):
```bash
docker build -t worker-console-app:1.0.0 .
```
*(Примечание: если вы уже собрали образ через Visual Studio в режиме `Release` или через `Build Docker Image`, повторно выполнять `docker build` не нужно — просто добавьте тег версии: `docker tag workerconsoleapp:latest worker-console-app:1.0.0`).*

Проверьте, что образ появился в локальном списке и оцените его размер:
```bash
docker images worker-console-app
```

### 3.2. Запуск контейнера с передачей настроек и подключением тома (Volume)
Запустим контейнер в фоновом режиме (`-d`), переопределим параметры через переменные окружения (`-e`) и примонтируем локальную папку для сохранения логов (`-v`):

* **Для PowerShell (Windows):**
```powershell
docker run -d --name my-worker --restart unless-stopped `
  -e ServiceSettings__EndpointUrl="https://production.api.local/health" `
  -e ServiceSettings__IntervalSeconds=3 `
  -e DATA_DIR="/app/data" `
  -v "${PWD}/worker_data:/app/data" `
  worker-console-app:1.0.0
```
*(Примечание: двойное подчеркивание `__` в Linux/Docker заменяет двоеточие `:` из структуры JSON-конфигурации .NET).*

### 3.3. Управление и просмотр логов
* Посмотреть вывод консоли работающего контейнера в реальном времени:
  ```bash
  docker logs -f my-worker
  ```
* Остановить и удалить контейнер (данные в папке `worker_data` на хосте при этом сохранятся):
  ```bash
  docker stop my-worker
  docker rm my-worker
  ```

---

## Этап 4. Варианты передачи Docker-образа и развертывание у клиента

Клиенту для запуска приложения **не нужны ни исходный код, ни Visual Studio** — только установленный Docker (Docker Desktop или Docker Engine). Передать готовый контейнер заказчику можно двумя способами:

### Способ 1. Через реестр контейнеров (Docker Hub, GitHub Container Registry, GitLab Registry) — рекомендуемый
1. Присвойте образу тег с именем вашего аккаунта/репозитория:
   ```bash
   docker tag worker-console-app:1.0.0 username/worker-console-app:1.0.0
   ```
2. Авторизуйтесь и отправьте образ в облачный реестр:
   ```bash
   docker login
   docker push username/worker-console-app:1.0.0
   ```
3. Клиенту достаточно передать один файл `docker-compose.yml`, после чего он развернет утилиту командой `docker compose up -d`.

### Способ 2. Офлайн-передача в виде `.tar`-архива (для закрытых корпоративных контуров)
Если сервер заказчика изолирован от интернета, комплект поставки состоит из **двух файлов**: `.tar`-архива с образом и файла `docker-compose.yml`.

1. **Действия разработчика (экспорт образа):**
   ```bash
   docker save -o worker-console-app-1.0.0.tar worker-console-app:1.0.0
   ```
   Передайте `worker-console-app-1.0.0.tar` и `docker-compose.yml` клиенту.

2. **Действия клиента (развертывание на своей машине/сервере):**
   * Создать любую рабочую папку (например, `C:\Apps\MyWorker` на Windows или `/opt/my-worker` на Linux) и положить туда оба полученных файла.
   * Открыть терминал в этой папке и импортировать образ в локальный Docker:
     ```bash
     docker load -i worker-console-app-1.0.0.tar
     ```
     *(После выполнения этой команды файл `.tar` можно удалить).*
   * При необходимости отредактировать параметры в `docker-compose.yml` (например, URL или интервал опроса) и запустить приложение в фоновом режиме одной командой:
     ```bash
     docker compose up -d
     ```
   * Для просмотра логов у клиента используется команда `docker logs -f worker-console-app`, для остановки — `docker compose down`.

---

## Этап 5. Подготовка файла `docker-compose.yml` для заказчика

Чтобы клиенту не приходилось запоминать длинные команды `docker run`, приложите к поставке готовый файл `docker-compose.yml`:

```yaml
services:
  worker-app:
    image: worker-console-app:1.0.0
    container_name: worker-console-app
    restart: unless-stopped
    environment:
      - ServiceSettings__EndpointUrl=https://api.example.com/v1/ping
      - ServiceSettings__IntervalSeconds=10
      - DATA_DIR=/app/data
    volumes:
      - ./data:/app/data
```
Флаг `-d` при вызове `docker compose up -d` запускает приложение в фоне (окно терминала можно закрыть), параметр `restart: unless-stopped` автоматически перезапускает контейнер после перезагрузки сервера клиента, а рядом с `docker-compose.yml` создается папка `data` для хранения логов и выходных файлов.

---

## Практические задания для самостоятельной работы

### Задание 1. Адаптация консольного приложения и отладка в Visual Studio
1. Убедитесь, что **Docker Desktop** запущен (статус `Engine running`). Создайте тестовый проект `OrderChecker` (или `WorkerConsoleApp`) и добавьте поддержку Docker через Visual Studio (**Добавить → Поддержка Docker → Linux**).
2. Задайте в параметрах отладки (`DockerfileRunArguments`) переменные `-e APP_MODE=Production -e DATA_DIR=/app/data -v "C:\Temp\docker_data:/app/data"`, поставьте точку останова (`F9`) и запустите отладку внутри Linux-контейнера по `F5`.
3. Откройте окно **Вид → Другие окна → Контейнеры**, проверьте вкладки **Среда**, **Журналы** и **Файлы**, а также убедитесь, что файл `test.txt` появился в `C:\Temp\docker_data`.

### Задание 2. Сборка боевого образа в Visual Studio (`Release`) и через CLI
1. Переключите конфигурацию проекта в Visual Studio на **`Release`** и соберите полноценный релизный образ (через `Ctrl + F5` или правой кнопкой на `Dockerfile` → **Собрать образ Docker**).
2. Присвойте собранному образу версионный тег `1.0.0` с помощью `docker tag` и сравните его размер с образом `mcr.microsoft.com/dotnet/sdk:8.0` через команду `docker images`.

### Задание 3. Переопределение конфигурации и проверка сохранности данных (Volumes)
1. Запустите контейнер через `docker compose up -d`, указав в `docker-compose.yml` нестандартный интервал `ServiceSettings__IntervalSeconds=2` и свой `EndpointUrl`.
2. Убедитесь через `docker logs`, что приложение подхватило значения из переменных окружения, а после выполнения `docker compose down` файл `worker.log` сохранился на вашем диске в папке `./data`.

### Задание 4. Подготовка офлайн-поставки для клиента и выпуск обновления (`1.1.0`)
1. Экспортируйте образ `worker-console-app:1.0.0` в архив `.tar` с помощью `docker save` и смоделируйте развертывание на стороне клиента в отдельной папке (загрузка через `docker load -i` и запуск через `docker compose up -d`).
2. Внесите изменение в код (обновите приветственное сообщение до версии `v1.1`), пересоберите образ с новым тегом `worker-console-app:1.1.0` и обновите версию в `docker-compose.yml`.
3. Перезапустите сервис командой `docker compose up -d` и убедитесь, что контейнер обновился без потери накопленного лога в `./data/worker.log`.

---

## Контрольные вопросы для самопроверки

1. **Почему в консольном приложении, предназначенном для Docker, категорически нельзя оставлять вызовы `Console.ReadKey()` или `Console.ReadLine()`?**
2. **В чем заключается преимущество многоэтапной сборки (`Multi-stage build`) в `Dockerfile` при упаковке .NET-приложений?**
3. **Зачем при передаче настроек .NET в Docker через переменные окружения используется двойное подчеркивание (`ServiceSettings__EndpointUrl`) вместо двоеточия (`:`)?**
4. **Что произойдет с файлами, которые приложение записывает в папку `/app/data` внутри контейнера, если при запуске не указать параметр `-v` (`volumes`) и выполнить `docker rm`?**
5. **Зачем в финальном образе `Dockerfile` выполняется переключение на пользователя `USER app` вместо работы от имени `root` по умолчанию?**
6. **В чем отличие сборки контейнера в конфигурации `Debug` (`Fast Mode`) от сборки в конфигурации `Release` (или через команду `Build Docker Image`) в Visual Studio?**
