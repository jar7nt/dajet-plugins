# DaJetPlugin.Cast

Плагин для **DaJet Script**, добавляющий безопасное преобразование значения произвольного типа в строку.

Основная задача — избежать падения скрипта, когда значения в заголовках сообщений RabbitMQ автоматически парсятся DaJet как числовые типы (`Int32`, `Int64` и т.д.) вместо строк.

В таких случаях попытка присвоить значение переменной типа `string` приводит к ошибке приведения типов.

Плагин выполняет безопасное преобразование:

```
object → string
```

## Пример использования

```sql
PROCESS @message.Headers.keyver_new
    WITH DaJetPlugin.Cast.ToString
    INTO @keyver_new
```

Если значение заголовка равно:

```
222
```

и было автоматически распознано как тип `Int32`, плагин преобразует его в строку:

```
"222"
```

вместо возникновения исключения приведения типов.

---

# Сборка

## Требования

- .NET SDK 8.0
- локальная копия репозитория **DaJet**

## Шаг 1. Собрать DaJet

```bash
git clone https://github.com/zhichkin/dajet
cd dajet
dotnet build -c Release
```

## Шаг 2. Скопировать зависимости

После сборки DaJet необходимо скопировать следующие файлы в папку `lib` данного проекта:

```
src/dajet-runtime/bin/Release/net8.0/DaJet.Runtime.dll
src/dajet-runtime/bin/Release/net8.0/DaJet.Scripting.dll
```

Структура проекта должна выглядеть примерно так:

```
DaJetPlugin.Cast
│
├─ src
│   └─ DaJetPlugin.Cast
│       ├─ ToString.cs
│       └─ DaJetPlugin.Cast.csproj
│
├─ lib
│   ├─ DaJet.Runtime.dll
│   └─ DaJet.Scripting.dll
│
└─ README.md
```

## Шаг 3. Собрать плагин

```bash
dotnet build -c Release
```

После сборки DLL плагина появится в каталоге:

```
bin/Release/net8.0/
```

---

# Установка

Скопируйте файл

```
DaJetPlugin.Cast.dll
```

в каталог выполнения DaJet:

```
dajet-host/bin
```

или в другую папку, из которой загружаются расширения DaJet.

После копирования необходимо перезапустить DaJet.

---

# Использование

Плагин используется как обычный `PROCESS` в DaJet Script:

```sql
PROCESS @value
    WITH DaJetPlugin.Cast.ToString
    INTO @result
```

Правила преобразования:

```
null → ""
любое значение → Convert.ToString(value, InvariantCulture)
```

---

# Назначение

Плагин предназначен для обработки данных интеграции, где значения могут автоматически менять тип при десериализации, например:

- заголовки RabbitMQ
- JSON данные
- параметры внешних систем

Использование плагина позволяет избежать ошибок вида:

```
Unable to cast object of type 'System.Int32' to type 'System.String'
```

---

# Лицензия

MIT