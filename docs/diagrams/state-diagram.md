# Диаграммы состояний

Описание жизненного цикла и состояний компонентов системы.

## Диаграммы

1. [**Жизненный цикл приложения**](./state-01-application-lifecycle.puml) — переходы между состояниями симуляции
2. [**Состояния Scanner**](./state-02-scanner.puml) — работа сканера паттернов
3. [**Взаимодействие Terrain ↔ Scanner**](./state-03-interaction.puml) — комбинации состояний
4. [**BitMatrix трансформации**](./state-04-bitmatrix-transformations.puml) — преобразования матриц

## Просмотр

### Онлайн
Откройте нужный `.puml` файл и вставьте содержимое на [PlantUML Online](http://www.plantuml.com/plantuml/uml/)

### VS Code
1. Установите расширение [PlantUML by jebbs](https://marketplace.visualstudio.com/items?itemName=jebbs.plantuml)
2. Откройте `.puml` файл
3. Нажмите `Alt+D` для предпросмотра

## Ключевые переходы

| Переход | Триггер | Действие |
|---------|---------|----------|
| Setup → Running | `StartButton_Click` | Инициализация `Terrain`, `Scanner`, запуск `SimulationLoop` |
| SimulationActive → Paused | `ToggleButton_Click` | `IsRunning = false` |
| Paused → SimulationActive | `ToggleButton_Click` | `IsRunning = true` |
| Enabled → Disabled | `ToggleScannerButton_Click` | `IsEnabled = false` |
| Disabled → Enabled | `ToggleScannerButton_Click` | `IsEnabled = true`, немедленный `Scan()` |
| Listening → Scanning | `TurnFinished` event | Запуск BFS и поиска паттернов |

## Описание диаграмм

### 1. Жизненный цикл приложения
Показывает основные состояния симуляции:
- **Setup**: Начальная настройка (ввод размеров поля)
- **Running**: Активная симуляция с двумя подсостояниями:
  - **SimulationActive**: Поле обновляется каждую секунду
  - **Paused**: Симуляция приостановлена, проверка состояния каждые 100мс

### 2. Состояния Scanner
Детальное описание работы сканера:
- **Initialized**: Загрузка и кэширование паттернов
- **Enabled**: Активное состояние, обработка событий `TurnFinished`
  - **Listening**: Ожидание события
  - **Scanning**: Активный поиск паттернов (BFS + сопоставление)
- **Disabled**: Игнорирование событий `TurnFinished`

### 3. Взаимодействие Terrain ↔ Scanner
Четыре возможных комбинации состояний:
- **Running + Enabled**: Нормальный режим работы
- **Running + Disabled**: Симуляция без поиска паттернов
- **Paused + Enabled**: Анализ статичного поля
- **Paused + Disabled**: Полная остановка

### 4. BitMatrix трансформации
Цикл преобразований матриц для генерации симметрий:
- **Rotate90**: Последовательность поворотов (90° → 180° → 270° → 360°)
- **Flip**: Горизонтальное отражение
- **GetAllSymmetries**: Генерация всех 8 уникальных симметрий для сопоставления

Эти симметрии кэшируются при загрузке паттернов для ускорения поиска.
