# Changelog

## 1.2.1

### Polski

- Dodano eksperymentalną kompilację All do testów Androida przez Fusion i wspólnej gry z PC. Zmiany bazują na PR #1 od boratsc.
- Poprawiono obsługę dotyku Parasite i Cowboya oraz synchronizację wyborów w Drafcie.
- Android: naprawiono łączenie z serwerem przy zakładaniu lobby online oraz wielosekundowe zatrzymanie gry przy wejściu do lobby.

### English

- Added an experimental All build for Android testing through Fusion and PC crossplay. Based on PR #1 by boratsc.
- Fixed touch input for Parasite and Cowboy, and improved draft pick synchronization.
- Android: fixed the server connection when hosting an online lobby and a freeze of several seconds when entering a lobby.

## 1.2.0

### Polski

- Dodano modyfikatory Quickdraw i Open Book.
- Rozszerzono ustawienia Exorcisty oraz zasady wygranych Gravediggera i Papetira przy obniżonym progu.
- Poprawiono start rozgrywki, przydział ról w Troll Lobby i synchronizację wychodzenia z lobby.

### English

- Added the Quickdraw and Open Book modifiers.
- Expanded Exorcist settings and added shared wins for Gravedigger and Papetir at reduced goals.
- Improved match startup, Troll Lobby role assignment, and lobby departure handling.

## 1.1.4 BETA-3

### Polski
- Powrót do bazy Town of Us Mira 1.7.9 Beta 1 i MiraAPI 0.6.0.
- Usprawniono uruchamianie gry i inicjalizację lobby.
- Naprawiono zapis ustawień MTOU po wczytaniu presetu.
- Mechanic skraca trwający cooldown stopniowo. Wielkość redukcji można ustawić.
- Nowa ikona Analysta.

### English
- Returned to the Town of Us Mira 1.7.9 Beta 1 and MiraAPI 0.6.0 baseline.
- Improved game startup and lobby initialization.
- Fixed MTOU settings persistence when applying a preset.
- Mechanic now reduces active cooldowns gradually. The reduction amount is configurable.
- New Analyst icon.

## 1.1.4 BETA-2

### Polski

**Zmieniono**
- Przejście na Among Us 2026.12.1 i MiraAPI 0.6.2.
- Ustawienia raportów Analysta i opcja pozwalająca Assassinowi strzelać Death.
- Odświeżone ikony i dźwięki wybranych ról.

**Naprawiono**
- Błąd inicjalizacji HUD i crash przy starcie gry.
- Synchronizację ustawień podczas dołączania oraz wysyłanie RPC Troll Lobby po rozłączeniu.
- Wygraną Death po wyrzuceniu ze spotkania, także przez Prosecutora.

### English

**Changes**
- Updated the target to Among Us 2026.12.1 and MiraAPI 0.6.2.
- Added Analyst report settings and an option for Assassin to guess Death.
- Refreshed icons and sounds for selected roles.

**Fixes**
- Fixed a HUD initialization error and a game startup crash.
- Fixed lobby settings sync when joining and a Troll Lobby RPC sent after disconnecting.
- Fixed Death claiming victory after ejection, including by Prosecutor.

**Windows x64 · Steam · Among Us 2026.12.1**

PL — Wypakuj paczkę do osobnej, czystej kopii gry, obok `Among Us.exe`. Wszyscy gracze potrzebują tej samej bety. Testy automatyczne przeszły. Tworzenie lobby online na komputerze zgłaszającego nadal wymaga potwierdzenia.

EN — Extract the package into a separate, clean copy of the game, next to `Among Us.exe`. Every player needs the same beta build. Automated checks passed. Online lobby creation on the affected player's machine is pending verification.


## 1.1.4 BETA-1

### Polski

#### Nowe role
- Analyst
- Mechanic
- Loan Shark

#### Nowe modyfikatory
- Overtime
- Heavy Hand

#### Nowości i zmiany
- Nowy pet **Og marmolada** i cztery nowe maski.
- Nowe warunki zwycięstwa ról neutralnych.
- Dynamiczne skalowanie wymagań ról.
- Ulepszony Troll Lobby i komenda `/trolloff`.

#### Poprawki
- Poprawiona stabilność lobby.
- Naprawione zadania Enigmy.
- Poprawki synchronizacji umiejętności i animacji kosmetyków.
- Optymalizacja wydajności i tekstur.

### English

#### New roles
- Analyst
- Mechanic
- Loan Shark

#### New modifiers
- Overtime
- Heavy Hand

#### Additions and changes
- New pet **Og marmolada** and four new masks.
- New victory conditions for Neutral roles.
- Dynamic scaling of role requirements.
- Improved Troll Lobby and added the `/trolloff` command.

#### Fixes
- Improved lobby stability.
- Fixed Enigma missions.
- Improved ability synchronization and cosmetic animations.
- Optimized performance and textures.

## 1.1.3

- New roles: **Cowboy**, **Dictator** and **Enigma**.
- New modifiers: **Ballistic Shield**, **Self-Destruct**, **Silence** and **Echo**.
- Added Troll Lobby, Sentry player cameras and Survivor team selection.
- Fixed Draft picks, meeting vote handling and Papetir curse tracking.

## 1.1.2 — 2026-12-05

- Added **Pelican (Neutral Killing)**: delayed Swallow, a configurable slowdown and meeting eliminations after reaching the round's swallow requirement.
- Added **Swap (Universal)**: change or cancel two meeting targets before voting ends; its single use is spent only when the swap takes effect.
- Added **Mini Marmolada** with native player animation and a corrected shadow; updated Hats and Pets pagination.
- Added delayed Papetir body placement, Plumber vent-use alerts and configurable body arrows for Gravedigger.
- Updated small-lobby role requirements, settings search, ability labels and cooldown presentation.
- Fixed Papetir report/curse handling, Necromancer meeting cleanup, stale body arrows and Freeplay modifier synchronization.
- Fixed mouse hover, dragging and text input affected by shared native method patches; improved startup diagnostics and asset loading.
- Expanded the read-only settings overview and moved Pestilence guessing to its role settings.
- Updated Pelican artwork and Doctor's reveal sound.

Release build and automated checks are recorded in docs/RELEASE_1.1.2.md. These do not replace live gameplay or multiplayer testing.

## 1.1.1 — 2026-11-26

- Added Manipulator, Gravedigger, Papetir and Hunger.
- Updated role abilities, target handling and client build compatibility checks.
- Updated Papetir corpse details to follow falling animation frames.
- Standardized ability icon sizes and increased cooldown digits by 30%.
- Prevented Practice diagnostic modifiers from being randomly assigned to dummies or inherited by Amnesiac.

Validation: Release builds and available automated checks passed. Live gameplay and multiplayer were not rerun for this release.
