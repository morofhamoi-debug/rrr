# EZID RUSSIA — Android 3D game

Небольшой low-poly прототип на Unity 6 для Android. Цель проекта — получить простой APK, который можно установить без Unity Editor.

## Что уже заложено в проект

- 3D-сцена с дорогой, домами, деревьями, фонарями и припаркованными машинами;
- персонаж от третьего лица;
- виртуальные кнопки движения и прыжка на Android;
- поворот камеры свайпом по правой части экрана;
- управление на компьютере: WASD / стрелки, Space — прыжок;
- минимальная графика для слабых устройств;
- автоматическое создание игровой сцены и сборка APK через GitHub Actions.

## Скачать игру

После успешной сборки APK появится здесь:

https://github.com/morofhamoi-debug/rrr/releases/latest/download/EZID-RUSSIA.apk

Страница проекта: https://morofhamoi-debug.github.io/rrr/

## Одноразовая настройка сборки Unity

GitHub Actions собирает Android APK через Unity 6. Для этого репозиторию нужен Unity Personal license secret:

1. Открой GitHub → репозиторий `rrr` → **Settings** → **Secrets and variables** → **Actions**.
2. Создай repository secret с именем **UNITY_LICENSE**.
3. Добавь три repository secrets: **UNITY_LICENSE** (полный текст .ulf-файла), **UNITY_EMAIL** (почта Unity) и **UNITY_PASSWORD** (пароль Unity). Не отправляй эти данные в чат и не добавляй их в код.
4. Открой **Actions** → **Build Android APK** → **Run workflow**.

GameCI требует Unity license для headless-сборки. Секрет хранится в GitHub Secrets и не должен попадать в файлы проекта или коммиты.

Инструкция GameCI по активации Personal license: https://game.ci/docs/github/activation/

## Где исходники

Открой папку `UnityProject` через Unity Hub. Сцена `Assets/Scenes/Main.unity` автоматически создаётся редакторским скриптом при открытии или во время CI-сборки.

## Важно

- APK предназначен для Android, архитектура ARM64.
- Это простой прототип, а не полноценная онлайн-игра и не копия Black Russia.
- Графика намеренно минимальная: стандартные примитивы Unity вместо тяжёлых 3D-моделей.
- APK считается готовым только после успешного завершения GitHub Actions и установки/проверки на реальном Android-устройстве.
