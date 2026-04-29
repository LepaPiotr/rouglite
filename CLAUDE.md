# Roguelite — Project Context for Claude

## Gra
Mobilna gra roguelite 2D inspirowana Archero.
- Auto-shoot (gracz automatycznie strzela do najbliższego wroga w zasięgu)
- Proceduralne generowanie pokoi / dungeonów
- Ulepszenia między pokojami (wybór 3 opcji)
- Widok top-down 2D

## Stack
- **Engine:** Godot 4.6 (.NET / C#)
- **Renderer:** Mobile
- **IDE:** JetBrains Rider
- **VCS:** Git

## Konwencje
- Język kodu: **C#**
- Nazewnictwo: PascalCase dla klas i metod, _camelCase dla prywatnych pól
- Jeden plik `.cs` na klasę, jeden plik `.tscn` na scenę
- Sceny w `scenes/`, zasoby w `resources/`, assety w `assets/`
- Komentarze i nazwy zmiennych: **angielski**

## Architektura
- **EventBus** (Autoload) — komunikacja między systemami bez bezpośrednich referencji
- **GameManager** (Autoload) — stan gry, przejścia między scenami
- Każdy enemy dziedziczy z `EnemyBase.cs`
- Projektyle przez object pool (`ProjectilePool`)

## Struktura katalogów
```
scenes/
  autoloads/    # GameManager, EventBus
  player/       # Player.tscn, Player.cs, komponenty
  enemies/      # EnemyBase.cs, konkretne typy wrogów
  projectiles/  # Projectile.cs, ProjectilePool.cs
  dungeon/      # DungeonGenerator.cs, Room.tscn
  ui/           # HUD.tscn, UpgradeScreen.tscn
resources/
  items/        # ItemData resources
  enemies/      # EnemyData resources
assets/
  sprites/
  audio/
```

## Fazy projektu
- [x] Faza 0 — Setup projektu, git, struktura
- [x] Faza 1 — Core loop: PlayerController, AutoShoot, EnemyBase, BasicRoom
- [ ] Faza 2 — Dungeon: proceduralne pokoje, RoomTransition
- [ ] Faza 3 — Roguelite loop: StatsComponent, UpgradeSystem, RunManager
- [ ] Faza 4 — Content: więcej wrogów, broni, boss

## Aktualna faza
**Faza 1** — DONE: PlayerController, AutoShoot, EnemyBase, BasicRoom, ProjectilePool  
**Następna faza: Faza 2** — Dungeon: proceduralne pokoje, RoomTransition
