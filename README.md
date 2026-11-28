# EZID RUSSIA — Unity Starter

Минимальный 3D-проект на Unity: небольшая площадка, персонаж от третьего лица, камера и управление с клавиатуры или сенсорных кнопок Android.

## Где находится проект

Открой папку **UnityProject** через Unity Hub.

## Версия Unity

Проект настроен под Unity 6 (6000.0). Сторонние ассеты и платные пакеты не используются.

При первом открытии редактор автоматически создаст сцену `Assets/Scenes/Main.unity` и добавит её в Build Settings.

## Управление

- ПК: WASD или стрелки.
- Android: четыре экранные кнопки в нижней левой части экрана.

## Сборка Android APK

1. Установи Unity Hub и Unity 6 с модулем **Android Build Support**.
2. В Unity Hub нажми **Add / Open** и выбери папку `UnityProject`.
3. Дождись импорта и автоматического создания сцены.
4. Открой **File → Build Profiles** (или **Build Settings** в более раннем интерфейсе).
5. Выбери **Android** и нажми **Switch Platform**.
6. Нажми **Build** и сохрани APK.

## Важно

Кнопка на сайте скачивает ZIP с **исходным Unity-проектом**, а не APK. Android может скачать и распаковать архив, но для открытия проекта в Unity Editor и сборки APK нужен компьютер с установленным Unity Hub.

## Структура

```
UnityProject/
  Assets/
    Editor/StarterSceneBuilder.cs
    Scripts/PlayerController.cs
    Scripts/FollowCamera.cs
  ProjectSettings/ProjectVersion.txt
```
