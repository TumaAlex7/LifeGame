# LifeGame - Архитектура приложения

Реализация игры "Жизнь Конвея" с поиском паттернов на C# с использованием Avalonia UI.

## Обзор архитектуры

Приложение построено на принципах **разделения ответственности** и **MVVM pattern**:
- **Model**: `BitMatrix`, `Terrain`, `RlePattern` — бизнес-логика игры
- **ViewModel**: `Scanner` — обработка и анализ данных для UI
- **View**: Avalonia XAML — визуализация

## Диаграммы

> **Все диаграммы используют PlantUML** для точной UML нотации с правильными типами стрелок и отношений.

- [Диаграмма классов](./diagrams/class-diagram.md) — структура основных компонентов
- [Диаграмма последовательности](./diagrams/sequence-diagram.md) — взаимодействие компонентов
- [Диаграмма состояний](./diagrams/state-diagram.md) — жизненный цикл симуляции

### Просмотр диаграмм

**Онлайн (рекомендуется):**
1. Откройте файл диаграммы в GitHub
2. Скопируйте код между ` ```plantuml` и ` ``` `
3. Вставьте на [PlantUML Online](http://www.plantuml.com/plantuml/uml/)

**VS Code:**
1. Установите расширение [PlantUML by jebbs](https://marketplace.visualstudio.com/items?itemName=jebbs.plantuml)
2. В `.vscode/settings.json` добавьте:
   ```json
   {
     "plantuml.server": "https://www.plantuml.com/plantuml",
     "plantuml.render": "PlantUMLServer"
   }
   ```
3. Откройте файл `.md` и нажмите `Alt+D`

## Ключевые компоненты

### Core (LifeGame)
- **`BitMatrix`** — эффективное хранение игрового поля через `BitArray`
- **`Terrain`** — управление симуляцией и правилами Conway's Game of Life
- **`Scanner`** — поиск известных паттернов на поле
- **`RlePattern`** — парсинг и кэширование паттернов в формате RLE
- **`DynamicBitMatrix`** — динамическое изменение размера матрицы

### UI (LifeGame.Avalonia)
- **`MainWindow`** — главное окно с контролами симуляции
- **`FavoritesWindow`** — визуализация найденных паттернов
- **Converters** — преобразование данных для отображения

## Основные паттерны проектирования

| Паттерн | Применение |
|---------|------------|
| **Observer** | `Terrain.TurnFinished` → `Scanner.Scan` |
| **Strategy** | Симметрии матриц (`Rotate90`, `Flip`) |
| **Factory Method** | `RlePattern.Parse()` |
| **State** | `Terrain.IsRunning`, `Scanner.IsEnabled` |
| **Template Method** | `BitMatrix.GetAllSymmetries()` |

## Производительность

Основные оптимизации:
- ✅ Кэширование всех симметрий паттернов при загрузке
- ✅ BFS для поиска связных компонент O(n) вместо O(n²)
- ✅ Early exit при сравнении матриц по размеру
- ✅ `BitArray` для компактного хранения (8× экономия памяти)

## Расширяемость

Архитектура позволяет легко:
- Добавлять новые паттерны (просто `.rle` файлы)
- Менять правила игры (модификация `Terrain.Turn`)
- Добавлять новые визуализации (новые `Window`)
- Интегрировать AI/ML анализ (подписка на `TurnFinished`)

