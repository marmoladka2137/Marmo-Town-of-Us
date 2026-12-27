# Modyfikatory

[English](MODIFIERS.md) · [Role](ROLES.pl.md)

Spis modyfikatorów dostępnych do przydzielenia. Niektóre zależą od konkretnej roli i ustawień hosta.

## Sojusze

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Lover](IntegratedTownOfUs/Modifiers/Game/Alliance/LoverModifier.cs) | Rozmawiaj z partnerem i przetrwajcie razem do ostatniej trójki. | ToU |

## Role zabijające — użytkowe

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Assassin](IntegratedTownOfUs/Modifiers/Game/Assailant/AssassinModifier.cs) | Odgaduj role na meetingach, aby zabijać cele. Pomyłka może cię zabić. | ToU |
| [Double Shot](IntegratedTownOfUs/Modifiers/Game/Assailant/DoubleShotModifier.cs) | Przeżyj pierwszą pomyłkę przy odgadywaniu roli. Kolejna cię zabija. | ToU |
| [Overclocker](IntegratedTownOfUs/Modifiers/Game/Assailant/OverclockerModifier.cs) | Tymczasowo skróć cooldowny, potem przez pewien czas są wydłużone. | ToU |
| [Triple Shot](Modifiers/TripleShotModifier.cs) | Przeżyj dwie pomyłki podczas odgadywania. Trzecia cię zabija. Wymaga odgadywania i wyklucza Double Shot. | MTOU |
| [Silence](Modifiers/SilenceModifier.cs) | Zabijaj bez doskoku do ofiary. Dla ról zabijających; host ustawia szansę i maksymalną liczbę graczy. Szansa 0% wyłącza losowe przydzielanie. | MTOU |
| [Heavy Hand](Modifiers/HeavyHandModifier.cs) | Odrzucaj ciała zabitych graczy na krótki dystans, zatrzymując je przed ścianami. Dla ról zabijających. | MTOU |

## Crewmate — sojusze

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Crewpostor](IntegratedTownOfUs/Modifiers/Game/Alliance/CrewpostorModifier.cs) | Wspieraj Impostorów. Zostań Traitorem, jeśli wszyscy Impostorzy zginą. | ToU |
| [Egotist](IntegratedTownOfUs/Modifiers/Game/Alliance/EgotistModifier.cs) | Wygrywasz wyłącznie, gdy Crewmate'i przegrywają, nawet po śmierci. | ToU |

## Crewmate

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Ballistic Shield](Modifiers/BallisticShieldModifier.cs) | Aktywuj raz na meetingu, aby blokować wszystkie strzały z odgadywania do jego końca. | MTOU |

## Crewmate — pasywne

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Multitasker](IntegratedTownOfUs/Modifiers/Game/Crewmate/MultitaskerModifier.cs) | Widzisz przez otwarte menu. | ToU |
| [Taskmaster](IntegratedTownOfUs/Modifiers/Game/Crewmate/TaskmasterModifier.cs) | Automatycznie wykonujesz jedno zadanie na początku każdej rundy. | ToU |

## Crewmate — pośmiertne

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Aftermath](IntegratedTownOfUs/Modifiers/Game/Crewmate/AftermathModifier.cs) | Twój zabójca musi użyć umiejętności na twoim ciele lub na sobie. | ToU |
| [Bait](IntegratedTownOfUs/Modifiers/Game/Crewmate/BaitModifier.cs) | Zabójca automatycznie zgłasza twoje ciało. | ToU |
| [Celebrity](IntegratedTownOfUs/Modifiers/Game/Crewmate/CelebrityModifier.cs) | Miejsce twojej śmierci i rola zabójcy są ogłaszane na meetingu. | ToU |
| [Diseased](IntegratedTownOfUs/Modifiers/Game/Crewmate/DiseasedModifier.cs) | Twój zabójca ma dłuższy cooldown zabijania. | ToU |
| [Frosty](IntegratedTownOfUs/Modifiers/Game/Crewmate/FrostyModifier.cs) | Twój zabójca zostaje spowolniony. | ToU |
| [Noisemaker](IntegratedTownOfUs/Modifiers/Game/Crewmate/NoisemakerModifier.cs) | Twoja śmierć wywołuje powiadomienie o położeniu ciała dla wszystkich. | ToU |
| [Rotting](IntegratedTownOfUs/Modifiers/Game/Crewmate/RottingModifier.cs) | Twoje ciało znika po opóźnieniu i nie można go zgłosić. | ToU |
| [Echo](Modifiers/EchoModifier.cs) | Po śmierci ujawnij na meetingu unikalne nazwy ról, które wcześniej weszły z tobą w udaną interakcję. | MTOU |

## Crewmate — użytkowe

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Investigator](IntegratedTownOfUs/Modifiers/Game/Crewmate/InvestigatorModifier.cs) | Widzisz ślady stóp graczy poza śladami ukrytymi przez niewidzialność. | ToU |
| [Operative](IntegratedTownOfUs/Modifiers/Game/Crewmate/OperativeModifier.cs) | Korzystaj z przenośnych kamer o ograniczonej baterii. | ToU |
| [Scientist](IntegratedTownOfUs/Modifiers/Game/Crewmate/ScientistModifier.cs) | Korzystaj z przenośnego Vitals o ograniczonej baterii. | ToU |
| [Spy](IntegratedTownOfUs/Modifiers/Game/Crewmate/SpyModifier.cs) | Widzisz kolory graczy w Admin. | ToU |

## Crewmate — widoczność

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Scout](IntegratedTownOfUs/Modifiers/Game/Crewmate/ScoutModifier.cs) | Widzisz dalej, ale tracisz tę przewagę podczas sabotażu świateł. | ToU |
| [Torch](IntegratedTownOfUs/Modifiers/Game/Crewmate/TorchModifier.cs) | Sabotaż świateł nie ogranicza twojego widzenia. | ToU |

## Ukrywający się — pasywne

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Multitasker](IntegratedTownOfUs/Modifiers/HnsGame/Crewmate/HnsMultitaskerModifier.cs) | Widzisz przez otwarte menu. | ToU |
| [Oblivious](IntegratedTownOfUs/Modifiers/HnsGame/Crewmate/HnsObliviousModifier.cs) | Nie otrzymujesz ostrzeżenia, gdy szukający jest blisko. | ToU |

## Ukrywający się — pośmiertne

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Frosty](IntegratedTownOfUs/Modifiers/HnsGame/Crewmate/HnsFrostyModifier.cs) | Twój zabójca zostaje spowolniony. | ToU |
| [Transporter](IntegratedTownOfUs/Modifiers/HnsGame/Crewmate/HnsTransporterModifier.cs) | Po śmierci zamień pozycję szukającego z losowym ukrywającym się graczem. | ToU |

## Ukrywający się — widoczność

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Giant](IntegratedTownOfUs/Modifiers/HnsGame/Crewmate/HnsGiantModifier.cs) | Stajesz się większy i łatwiejszy do zauważenia przez szukającego. | ToU |
| [Mini](IntegratedTownOfUs/Modifiers/HnsGame/Crewmate/HnsMiniModifier.cs) | Stajesz się mniejszy i łatwiej się ukrywasz. | ToU |

## Impostor

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Self-Destruct](Modifiers/SelfDestructModifier.cs) | Uruchom odliczanie 7 sekund, po którym giniesz wraz ze wszystkimi w promieniu wybuchu. | MTOU |

## Impostor — pasywne

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Circumvent](IntegratedTownOfUs/Modifiers/Game/Impostor/CircumventModifier.cs) | Korzystanie z ventów jest ograniczone lub wyłączone zależnie od ustawień. | ToU |
| [Deadly Quota](IntegratedTownOfUs/Modifiers/Game/Impostor/DeadlyQuotaModifier.cs) | Wykonaj przydzieloną liczbę zabójstw, aby nie przegrać. | ToU |
| [Quickdraw](Modifiers/QuickdrawModifier.cs) | Pierwsze zabójstwo po spotkaniu jest gotowe szybciej. Sabotaż Impostora anuluje bonus. | MTOU |
| [Saboteur](IntegratedTownOfUs/Modifiers/Game/Impostor/SaboteurModifier.cs) | Sabotaże mają krótszy cooldown. | ToU |
| [Simp](Modifiers/SimpModifier.cs) | Chroń losowy cel przed wyrzuceniem. Do jego wyrzucenia cooldown zabijania jest krótszy o 25%, a potem dłuższy. | MTOU |
| [Underdog](IntegratedTownOfUs/Modifiers/Game/Impostor/UnderdogModifier.cs) | Zabijaj szybciej, gdy jesteś ostatnim Impostorem. | ToU |

## Impostor — pośmiertne

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Telepath](IntegratedTownOfUs/Modifiers/Game/Impostor/TelepathModifier.cs) | Dowiaduj się o zabójstwach drużyny i opcjonalnie skracaj jej cooldown. Ustawienia mogą ujawniać miejsca zabójstw i śmierć sojuszników. | ToU |

## Impostor — użytkowe

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Disperser](IntegratedTownOfUs/Modifiers/Game/Impostor/DisperserModifier.cs) | Przenieś graczy do losowych ventów, z wyjątkiem nieruchomych. Nie łączy się z innymi modyfikatorami mającymi przycisk. | ToU |

## Uniwersalne — pasywne

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Balloon](Modifiers/BalloonModifier.cs) | Gracze, którzy użyją na tobie umiejętności, otrzymują widoczny balon. | MTOU |
| [Big Brain](Modifiers/BigBrainModifier.cs) | Jeśli przeżyjesz, na meetingu poznasz role graczy, którzy użyli na tobie umiejętności. Bez nicków i dodatkowej ochrony. | MTOU |
| [Drunk](IntegratedTownOfUs/Modifiers/Game/Universal/DrunkModifier.cs) | Masz odwrócone sterowanie, ale zwykłe blokady umiejętności cię nie dotyczą. | ToU |
| [Immovable](IntegratedTownOfUs/Modifiers/Game/Universal/ImmovableModifier.cs) | Umiejętności i meetingi nie mogą cię przemieszczać. | ToU |
| [Kemada](Modifiers/KemadaModifier.cs) | Twoje głosy są losowane spośród uprawnionych żywych graczy. | MTOU |
| [One More Chance](Modifiers/OneMoreChanceModifier.cs) | Zignoruj jedną karę za błędne zabójstwo jako Sheriff, Officer, Jailor lub Furas. Ofiara nadal ginie. | MTOU |
| [Sixth Sense](IntegratedTownOfUs/Modifiers/Game/Universal/SixthSenseModifier.cs) | Wiesz, kiedy ktoś używa na tobie umiejętności. | ToU |
| [Sleuth](IntegratedTownOfUs/Modifiers/Game/Universal/SleuthModifier.cs) | Poznajesz role graczy, których ciała zgłaszasz. | ToU |
| [Tiebreaker](IntegratedTownOfUs/Modifiers/Game/Universal/TiebreakerModifier.cs) | Twój głos rozstrzyga remis. | ToU |
| [Hunger](Modifiers/HungerModifier.cs) | Każde zgłoszone ciało zwiększa twoją prędkość do końca gry. | MTOU |
| [Open Book](Modifiers/OpenBookModifier.cs) | Gdy wylatujesz w głosowaniu, wszyscy poznają twoją dokładną rolę. | MTOU |
| [Overtime](Modifiers/OvertimeModifier.cs) | Cooldowny umiejętności odnawiają się szybciej po każdym meetingu, aż do ustawionego limitu skrócenia. | MTOU |

## Uniwersalne — użytkowe

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Button Barry](IntegratedTownOfUs/Modifiers/Game/Universal/ButtonBarryModifier.cs) | Zwołaj awaryjny meeting z dowolnego miejsca. | ToU |
| [Radar](IntegratedTownOfUs/Modifiers/Game/Universal/RadarModifier.cs) | Strzałka wskazuje najbliższego gracza. | ToU |
| [Satellite](IntegratedTownOfUs/Modifiers/Game/Universal/SatelliteModifier.cs) | Lokalizuj ciała na mapie w ramach ograniczonej liczby użyć. | ToU |

## Uniwersalne — widoczność

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Flash](IntegratedTownOfUs/Modifiers/Game/Universal/FlashModifier.cs) | Poruszasz się szybciej. | ToU |
| [Giant](IntegratedTownOfUs/Modifiers/Game/Universal/GiantModifier.cs) | Stajesz się większy i wolniejszy. | ToU |
| [Mini](IntegratedTownOfUs/Modifiers/Game/Universal/MiniModifier.cs) | Stajesz się mniejszy i szybszy. | ToU |
| [Shy](IntegratedTownOfUs/Modifiers/Game/Universal/ShyModifier.cs) | Stajesz się przezroczysty, gdy stoisz w miejscu. Widoczność podczas Comms zależy od ustawień. | ToU |

## Dostępność

- **One More Chance:** Tylko Sheriff, Officer, Jailor i Furas.
- **Simp:** Tylko Impostorzy.
- **Triple Shot:** Impostorzy i Neutrale mogący odgadywać role, wyklucza Double Shot.
- **Big Brain:** Dostępność dla frakcji zależy od ustawień.
- Tarcze, oznaczenia ról i tymczasowe efekty są nakładane przez umiejętności. Nie są losowane jako modyfikatory lobby.

Szanse, liczebność i limity można ustawić w lobby.

## Uniwersalne

| Modyfikator | Efekt | Pochodzenie |
|---|---|---|
| [Swap](Modifiers/SwapModifier.cs) | Zamień głosy oddane na dwóch żywych graczy. Wybór można zmieniać lub anulować do końca głosowania. Jedno użycie zużywa się dopiero po zamianie. | MTOU |
