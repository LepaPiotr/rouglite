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
- **EventBus** (Autoload) — sygnały: EnemyDied, PlayerDied, PlayerHPChanged, RoomCleared
- **GameManager** (Autoload) — stan gry
- **RunManager** (Autoload) — statystyki gracza per-run (HP, Speed, FireRate, Range, Damage, ProjectileCount)
- **DungeonGenerator** (Autoload) — postęp runu, konfiguracja pokoi, IsBossRoom
- Każdy enemy dziedziczy z `EnemyBase.cs`
- Projektyle przez object pool (`ProjectilePool`)
- HP wyświetlane jako punkty (np. "HP: 75/100"), nie procenty

## Struktura katalogów
```
scenes/
  autoloads/    # EventBus, GameManager, RunManager, DungeonGenerator
  player/       # Player.tscn, Player.cs, AutoShoot.cs, StatsComponent.cs
  enemies/      # EnemyBase, BasicEnemy, FastEnemy, TankEnemy, BossEnemy
  projectiles/  # Projectile.cs, ProjectilePool.cs
  dungeon/      # DungeonGenerator.cs, Room.tscn, RoomExit.tscn
  ui/           # HUD.tscn, UpgradeScreen.tscn, FadeLayer.tscn
resources/
  items/
  enemies/
assets/
  sprites/
  audio/
```

## Fazy projektu
- [x] Faza 0 — Setup projektu, git, struktura
- [x] Faza 1 — Core loop: PlayerController, AutoShoot, EnemyBase, BasicRoom
- [x] Faza 2 — Dungeon: proceduralne pokoje, RoomTransition, FadeLayer
- [x] Faza 3 — Roguelite loop: StatsComponent, UpgradeSystem, RunManager, HUD
- [x] Faza 4 — Content: FastEnemy, TankEnemy, BossEnemy, spread shot, boss rooms

## Aktualna faza
**Wszystkie fazy ukończone.** Gra jest grywalnym prototypem — 10 pokoi, boss na pokoju 5 i 10,
12 ulepszeń, system obrażeń kontaktowych, fade transitions.
