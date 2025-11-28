# Диаграмма последовательности

## Инициализация приложения

```plantuml
@startuml Initialization

actor User
participant "MainWindow" as MW
participant "Terrain" as T
participant "Scanner" as S
participant "FavoritesWindow" as FW
participant "RlePattern" as RP

User -> MW: Вводит Width/Height
User -> MW: Нажимает Start

activate MW
MW -> T: new Terrain(width, height)
activate T
T -> T: Randomize cells
T --> MW: terrain
deactivate T

MW -> S: new Scanner(terrain)
activate S
S -> RP: LoadPatterns()
RP --> S: List<RlePattern>
S -> T: Subscribe to TurnFinished
deactivate S

MW -> FW: new FavoritesWindow(terrain)
activate FW
FW -> S: Initial Scan(cells)
S --> FW: PatternMatches
deactivate FW

MW -> T: Task.Run(SimulationLoop)
deactivate MW

@enduml
```

## Основной цикл симуляции

```plantuml
@startuml SimulationLoop

participant "Terrain" as T
participant "BitMatrix" as BM
participant "Scanner" as S
participant "FavoritesWindow" as FW

loop Каждую секунду
    group IsRunning == true
        T -> T: Turn()
        activate T
        T -> BM: Turn(cells)
        BM --> T: newCells
        T -> T: PropertyChanged(Cells)
        T -> S: TurnFinished event
        deactivate T
    end
    
    group IsEnabled == true
        S -> S: Scan(cells)
        activate S
        note right: BFS для компонент\nFindPattern для каждой
        S -> S: BFS для компонент
        S -> S: FindPattern для каждой
        S -> S: PropertyChanged(PatternMatchesFlat)
        deactivate S
        S -> FW: Update UI
    end
    
    T -> T: Thread.Sleep(1000)
end

@enduml
```

## Управление состоянием

```plantuml
@startuml StateControl

actor User
participant "MainWindow" as MW
participant "Terrain" as T
participant "FavoritesWindow" as FW
participant "Scanner" as S

== Пауза симуляции ==
User -> MW: Нажимает Pause
MW -> T: ToggleSimulation()
T -> T: IsRunning = false
T -> MW: PropertyChanged
MW -> MW: Обновить текст кнопки

== Отключение сканера ==
User -> FW: Нажимает Disable Scanner
FW -> S: ToggleScanning()
S -> S: IsEnabled = false
S -> FW: PropertyChanged
FW -> FW: Обновить текст кнопки

== Включение сканера (с немедленным сканом) ==
User -> FW: Нажимает Enable Scanner
FW -> S: ToggleScanning()
activate S
S -> S: IsEnabled = true
S -> T: GetCells()
T --> S: current cells
S -> S: Scan(cells)
S -> FW: PropertyChanged
deactivate S
FW -> FW: Обновить UI

@enduml
```

## Поиск паттернов (детально)

```plantuml
@startuml PatternDetection

participant "Scanner" as S
participant "BitMatrix" as BM
participant "RlePattern" as RP

S -> S: Scan(cells)
activate S

loop Для каждой клетки (x, y)
    alt Клетка живая и не посещена
        S -> S: BuildComponent(x, y)
        activate S #lightblue
        note right: BFS по 8 соседям
        S --> S: BitMatrix component
        deactivate S
        
        S -> S: FindPattern(component)
        activate S #lightyellow
        
        loop Для каждого паттерна
            S -> RP: Matches(component)
            activate RP
            
            loop Для каждой симметрии в кэше
                RP -> BM: Equals(component)
                alt Совпадение найдено
                    BM --> RP: true
                    RP --> S: true
                    S --> S: return patternIndex
                end
            end
            
            deactivate RP
        end
        
        deactivate S
        
        alt Паттерн найден
            S -> S: Записать в PatternMatches
            note right: Помечаем все клетки\nнайденного паттерна
        end
    end
end

S -> S: PropertyChanged(PatternMatchesFlat)
deactivate S

@enduml
```

## Ключевые моменты

1. **Асинхронность**: `SimulationLoop` выполняется в фоновом потоке (`Task.Run`)
2. **Observer pattern**: `TurnFinished` event связывает `Terrain` и `Scanner`
3. **Оптимизация**: Кэш симметрий в `RlePattern` вычисляется один раз при загрузке
4. **BFS**: Поиск связных компонент за O(n) вместо наивного O(n²)
5. **Управление состоянием**: Независимое включение/выключение симуляции и сканера

