# UML Диаграммы

Все диаграммы выполнены в формате PlantUML (`.puml`) для точной UML нотации.

## Структура

### Диаграмма классов
- **[class-diagram.puml](./class-diagram.puml)** — структура всех классов и их отношений
- [Описание](./class-diagram.md)

### Диаграммы последовательности
- **[sequence-01-initialization.puml](./sequence-01-initialization.puml)** — инициализация приложения
- **[sequence-02-simulation-loop.puml](./sequence-02-simulation-loop.puml)** — основной цикл симуляции
- **[sequence-03-state-control.puml](./sequence-03-state-control.puml)** — управление состоянием
- **[sequence-04-pattern-detection.puml](./sequence-04-pattern-detection.puml)** — детальный поиск паттернов
- [Описание всех](./sequence-diagram.md)

### Диаграммы состояний
- **[state-01-application-lifecycle.puml](./state-01-application-lifecycle.puml)** — жизненный цикл приложения
- **[state-02-scanner.puml](./state-02-scanner.puml)** — состояния Scanner
- **[state-03-interaction.puml](./state-03-interaction.puml)** — взаимодействие Terrain ↔ Scanner
- **[state-04-bitmatrix-transformations.puml](./state-04-bitmatrix-transformations.puml)** — трансформации BitMatrix
- [Описание всех](./state-diagram.md)

## Просмотр диаграмм

### Онлайн (рекомендуется)
1. Откройте нужный `.puml` файл
2. Скопируйте всё содержимое
3. Вставьте на [PlantUML Online Server](http://www.plantuml.com/plantuml/uml/)

### Visual Studio Code
1. Установите расширение: [PlantUML by jebbs](https://marketplace.visualstudio.com/items?itemName=jebbs.plantuml)
2. Настройте сервер в `.vscode/settings.json`:
   ```json
   {
     "plantuml.server": "https://www.plantuml.com/plantuml",
     "plantuml.render": "PlantUMLServer"
   }
   ```
3. Откройте `.puml` файл и нажмите `Alt+D`

### IntelliJ IDEA / Rider
1. Установите плагин PlantUML Integration
2. Откройте `.puml` файл
3. Предпросмотр откроется автоматически

### Локальная генерация PNG/SVG
Требует установленный PlantUML:
```bash
# Arch Linux
sudo pacman -S plantuml

# Ubuntu/Debian
sudo apt install plantuml

# Генерация
plantuml *.puml                    # PNG
plantuml -tsvg *.puml              # SVG
plantuml -tpng -o ../images *.puml # PNG в папку ../images
```

## Преимущества PlantUML

✅ **Текстовый формат** — удобно для версионирования  
✅ **Правильная UML нотация** — разные типы стрелок видны визуально  
✅ **Кроссплатформенность** — работает везде, где есть Java  
✅ **Интеграция** — поддержка в IDE и онлайн-сервисах  
✅ **Читаемость** — код диаграммы понятен без рендеринга  

