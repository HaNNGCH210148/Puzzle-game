# Save System — Database Diagram (Markdown)

T?p này mô t? c?u trúc d? li?u l?u game và m?i quan h? gi?a các thành ph?n l?u/load.

## ASCII diagram

SaveLoader (reads JSON/TextAsset)
  |
  v applies -> sets scene/clues/player pos
+----------------------+       uses        +---------------------+
|      SaveLoader      | ----------------> |      SaveManager    |
| - TextAsset jsonFile |                   | - SavePath          |
| - bool loadSceneIfDifferent|              |                     |
| - bool autoApplyOnAssign  |               | + SaveGame(data)    |
| + ApplyFromTextAsset()    |               | + LoadGame()        |
| + Apply(SaveData)         |               | + DeleteSave()      |
+----------------------+                   +---------------------+
           |
           | applies -> sets scene/clues/player pos
           v
+----------------------+
|      SaveData        |   (persisted as JSON at SavePath)
| - int sceneBuildIndex|
| - int currentClue    |
| - float playerPosX   |
| - float playerPosY   |
| - float playerPosZ   |
| + static FromSceneAndTransform(...) |
| + GetPlayerPosition() |
+----------------------+
           ^
           | created by
           |
+----------------------+            +----------------------+
|    ClueManager       |    calls   |    SaveController    |
| - GameObjects clue1/2/3| <------> | - saveKey (F5)       |
| - currentClue         |  SaveNow   | - autoSaveOnQuit     |
| - ShowNextLevelPanel()|           | + SaveNow() -> SaveManager.SaveGame(...)
+----------------------+            +----------------------+

## SaveData fields (chi ti?t)

- sceneBuildIndex (int): build index c?a scene hi?n t?i.
- currentClue (int): s? m?nh ?ã thu (1..3).
- playerPosX/Y/Z (float): v? trí player.

File JSON l?u ?: `Application.persistentDataPath/savegame.json`.

Ví d? JSON:

```json
{
  "sceneBuildIndex": 3,
  "currentClue": 1,
  "playerPosX": 2.53,
  "playerPosY": 2.93,
  "playerPosZ": -10.86
}
```

## PlantUML (copy vào file .puml ho?c vào https://www.plantuml.com/plantuml/)

```plantuml
@startuml
left to right direction
skinparam packageStyle rectangle

entity "SaveData (table)" as SaveData {
  * sceneBuildIndex : int
  * currentClue     : int
  * playerPosX      : float
  * playerPosY      : float
  * playerPosZ      : float
  --
  # FromSceneAndTransform()
  # GetPlayerPosition()
}

package "Services" {
  object "SaveManager (service)" as SaveManager {
    + SaveGame(SaveData)
    + LoadGame() : SaveData
    + DeleteSave()
  }

  object "SaveLoader (tool)" as SaveLoader {
    + Apply(SaveData)
    + ApplyFromTextAsset()
  }
}

package "Runtime" {
  object "ClueManager" as ClueManager {
    - currentClue : int
    + NextClue()
    + ShowNextLevelPanel()
  }

  object "SaveController" as SaveController {
    + SaveNow()
  }
}

SaveManager --> SaveData : "persists (JSON)"
SaveLoader --> SaveData : "reads from TextAsset / file"
SaveController --> SaveManager : "calls SaveGame"
ClueManager --> SaveManager : "calls SaveGame (NextClue)"
SaveLoader ..> ClueManager : "applies currentClue / sets objects"

note right of SaveData
  Location: Application.persistentDataPath/savegame.json
  Format: JSON (JsonUtility)
end note

@enduml
```

## H??ng d?n xu?t ?nh

- Online: vào https://www.plantuml.com/plantuml/ ? dán n?i dung PlantUML ? Render ? l?u PNG/SVG.
- Trong VSCode: cài extension PlantUML ? m? file `.puml` ? Export Current Diagram ? PNG/SVG.
- CLI: `java -jar plantuml.jar -tpng path/to/file.puml` (c?n Java + Graphviz/plantuml).

---
File ?ã l?u: `Assets/Diagrams/save_database_diagram.md`