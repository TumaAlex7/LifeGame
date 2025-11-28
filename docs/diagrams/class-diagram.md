# Диаграмма классов

> **Примечание**: Для корректного отображения используйте [PlantUML онлайн](http://www.plantuml.com/plantuml/uml/) или плагин PlantUML для вашей IDE.

```plantuml
@startuml LifeGame Class Diagram

skinparam classAttributeIconSize 0
skinparam shadowing false

' ========== Interfaces ==========
interface INotifyPropertyChanged {
    +{event} PropertyChanged
}

' ========== Core Data Structures ==========
class BitMatrix {
    +Height : int
    +Width : int
    +Bits : BitArray
    +this[x:int, y:int] : bool
    --
    +Clone() : BitMatrix
    +Rotate90() : BitMatrix
    +Flip() : BitMatrix
    +GetAllSymmetries() : IEnumerable<BitMatrix>
    +Equals(other:BitMatrix) : bool
    +IsEqual(other:BitMatrix) : bool
    +TryGet(x:int, y:int) : bool
}

class DynamicBitMatrix {
    -_matrix : BitMatrix
    --
    +Height : int
    +Width : int
    +Matrix : BitMatrix
    --
    +Insert(x:int, y:int, value:bool)
    +InsertRow(row:BitArray, index:int)
    +InsertColumn(column:BitArray, index:int)
    +Trim()
}

' ========== Game Logic ==========
class Terrain {
    +Width : int
    +Height : int
    +Cells : BitMatrix
    +IsRunning : bool
    +{event} TurnFinished
    --
    +Turn()
    +SimulationLoop()
    +ToggleSimulation()
    -{static} CountAliveNeighbors(cells:BitMatrix, x:int, y:int) : int
    +{static} Turn(cells:BitMatrix) : BitMatrix
}

' ========== Pattern Recognition ==========
class RlePattern {
    +Name : string
    +Description : string
    +States : List<BitMatrix>
    -_allSymmetries : List<BitMatrix>
    --
    +{static} Parse(rle:string) : RlePattern
    +Matches(cells:BitMatrix) : bool
    -{static} GetAllStates(state:BitMatrix) : IEnumerable<BitMatrix>
}

class Scanner {
    +Height : int
    +Width : int
    +Patterns : List<RlePattern>
    +PatternMatches : int[,]
    +PatternMatchesFlat : IEnumerable<int>
    +IsEnabled : bool
    -_terrain : Terrain
    --
    +Scan(cells:BitMatrix)
    +ToggleScanning()
    -FindPattern(cells:BitMatrix) : int
    -LoadPatterns()
}

' ========== UI Layer ==========
class MainWindow <<Avalonia.Window>> {
    -_terrain : Terrain
    --
    +StartButton_Click()
    +ToggleButton_Click()
}

class FavoritesWindow <<Avalonia.Window>> {
    -_scanner : Scanner
    --
    +ToggleScannerButton_Click()
}

' ========== Relationships ==========

' Interfaces
BitMatrix ..|> INotifyPropertyChanged
Terrain ..|> INotifyPropertyChanged
Scanner ..|> INotifyPropertyChanged

' Composition & Aggregation
DynamicBitMatrix o-- BitMatrix : wraps
Terrain *-- BitMatrix : manages
RlePattern *-- "many" BitMatrix : states
Scanner o-- Terrain : observes
Scanner o-- "many" RlePattern : patterns

' Dependencies
Scanner ..> BitMatrix : analyzes
Terrain ..> BitMatrix : uses
MainWindow ..> Terrain : controls
FavoritesWindow ..> Scanner : displays

' Notes
note right of Scanner
    Observer pattern:
    Подписывается на TurnFinished
    для автоматического сканирования
end note

note right of RlePattern
    Кэширует все симметрии
    при загрузке для быстрого
    сопоставления
end note

note bottom of BitMatrix
    Эффективное хранение через BitArray:
    8× экономия памяти
end note

@enduml
```

## Описание классов

### Core слой (LifeGame)

**`BitMatrix`** — Основная структура данных для представления игрового поля
- Использует `BitArray` для эффективного хранения
- Поддерживает трансформации (поворот, отражение)
- Реализует сравнение с учётом симметрий

**`DynamicBitMatrix`** — Обёртка для динамического изменения размера
- Позволяет добавлять/удалять строки и столбцы
- Автоматическое расширение при вставке за границами
- Удаление пустых границ (trim)

**`Terrain`** — Управление игровым полем и симуляцией
- Реализует правила Conway's Game of Life
- Генерирует события при каждом ходе
- Управление состоянием (пауза/возобновление)

**`RlePattern`** — Представление и распознавание паттернов
- Парсинг RLE формата
- Предвычисление всех состояний и симметрий
- Быстрое сопоставление через кэш

**`Scanner`** — Анализ поля и поиск паттернов
- BFS для поиска связных компонент
- Сопоставление с библиотекой паттернов
- Управление состоянием сканирования

### UI слой (LifeGame.Avalonia)

**`MainWindow`** — Главное окно приложения
- Настройка начальных параметров
- Управление симуляцией (старт/пауза)
- Отображение игрового поля

**`FavoritesWindow`** — Окно найденных паттернов
- Визуализация результатов сканирования
- Управление сканером
- Подсказки с описанием паттернов

