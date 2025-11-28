# Диаграмма состояний

## Жизненный цикл приложения

```plantuml
@startuml ApplicationLifecycle

[*] --> Setup : Запуск приложения

Setup --> Running : Start clicked

state Running {
    [*] --> SimulationActive
    
    state SimulationActive {
        [*] --> Computing
        Computing --> Updating : Turn complete
        Updating --> Notifying : Cells updated
        Notifying --> Computing : TurnFinished event
        
        Computing : Применение правил\nConway's Game of Life
    }
    
    SimulationActive --> Paused : Pause clicked
    Paused --> SimulationActive : Resume clicked
    
    state Paused {
        [*] --> Idle
        Idle : Ожидание возобновления\n(Thread.Sleep 100ms)
    }
}

@enduml
```

## Состояния Scanner

```plantuml
@startuml ScannerStates

[*] --> Initialized : Scanner created

state Initialized {
    [*] --> LoadingPatterns
    LoadingPatterns --> CachingSymmetries : Patterns loaded
    CachingSymmetries --> Ready : Symmetries cached
    
    CachingSymmetries : Предвычисление всех\nсимметрий паттернов
}

Ready --> Enabled : Default state

state Enabled {
    [*] --> Listening
    Listening --> Scanning : TurnFinished event
    
    state Scanning {
        [*] --> BuildingComponents
        BuildingComponents --> MatchingPatterns : Components found
        MatchingPatterns --> UpdatingMatches : Patterns identified
        UpdatingMatches --> NotifyingUI : Matches updated
        
        BuildingComponents : BFS для поиска\nсвязных областей
    }
    
    Scanning --> Listening : Scan complete
}

Enabled --> Disabled : Disable Scanner clicked
Disabled --> Enabled : Enable Scanner clicked

state Disabled {
    [*] --> Ignoring
    Ignoring : TurnFinished events игнорируются
}

Enabled --> Scanning : Manual trigger on enable

@enduml
```

## Взаимодействие состояний Terrain и Scanner

```plantuml
@startuml TerrainScannerInteraction

state "Terrain State" as TS {
    state "Running" as TR
    state "Paused" as TP
}

state "Scanner State" as SS {
    state "Enabled" as SE
    state "Disabled" as SD
}

state Combined {
    state "Running + Enabled" as RE {
        RE : Нормальный режим:\n- Симуляция активна\n- Сканирование на каждом ходу
    }
    
    state "Running + Disabled" as RD {
        RD : Только симуляция:\n- Игра продолжается\n- Паттерны не ищутся
    }
    
    state "Paused + Enabled" as PE {
        PE : Анализ без изменений:\n- Игра на паузе\n- Сканер готов к работе\n- Ручное сканирование доступно
    }
    
    state "Paused + Disabled" as PD {
        PD : Полная остановка:\n- Игра на паузе\n- Сканирование отключено
    }
}

[*] --> TS
[*] --> SS

TS --> Combined
SS --> Combined

note right of Combined
    Четыре возможных комбинации
    состояний системы
end note

@enduml
```

## BitMatrix трансформации

```plantuml
@startuml BitMatrixTransformations

[*] --> Original : BitMatrix created

state Original {
    [*] --> Stored
}

Original --> Rotated90 : Rotate90()
Original --> Flipped : Flip()
Original --> AllSymmetries : GetAllSymmetries()

state Rotated90 {
    [*] --> R1
    R1 : 90°
    R1 --> R2 : Rotate90()
    R2 : 180°
    R2 --> R3 : Rotate90()
    R3 : 270°
    R3 --> Original : Rotate90()
}

state Flipped {
    [*] --> F1
    F1 : Horizontal flip
}

state AllSymmetries {
    [*] --> S0
    S0 : Original
    S0 --> S1
    S1 : Rotate 90°
    S1 --> S2
    S2 : Rotate 180°
    S2 --> S3
    S3 : Rotate 270°
    S3 --> S4
    S4 : Flip
    S4 --> S5
    S5 : Flip + Rotate 90°
    S5 --> S6
    S6 : Flip + Rotate 180°
    S6 --> S7
    S7 : Flip + Rotate 270°
    
    note right of S7
        8 уникальных симметрий
        для сопоставления паттернов
    end note
}

@enduml
```

## Ключевые переходы

| Переход | Триггер | Действие |
|---------|---------|----------|
| Setup → Running | `StartButton_Click` | Инициализация `Terrain`, `Scanner`, запуск `SimulationLoop` |
| SimulationActive → Paused | `ToggleButton_Click` | `IsRunning = false` |
| Paused → SimulationActive | `ToggleButton_Click` | `IsRunning = true` |
| Enabled → Disabled | `ToggleScannerButton_Click` | `IsEnabled = false` |
| Disabled → Enabled | `ToggleScannerButton_Click` | `IsEnabled = true`, немедленный `Scan()` |
| Listening → Scanning | `TurnFinished` event | Запуск BFS и поиска паттернов |
