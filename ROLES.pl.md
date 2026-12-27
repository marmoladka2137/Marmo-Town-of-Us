# Role

[English](ROLES.md) · [Modyfikatory](MODIFIERS.pl.md)

Krótkie opisy standardowych ról. Kategorie odpowiadają frakcjom i typom w grze. Inne tryby mogą mieć osobne warianty ról. Ustawienia hosta wpływają na limity i działanie umiejętności.

Lokalna beta zawiera wybrane dźwięki intro oraz odświeżone ikony zdolności i ról z Town of Us: Mira 1.8.0. Zobacz [autorów zasobów](ASSET_CREDITS.md).

## Crewmate — duchy

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Haunter](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateAfterlife/HaunterRole.cs) | Wykonaj zadania ducha, aby ujawnić Impostorów. Strzałki w obu kierunkach zależą od ustawień. Impostorzy mogą cię złapać. | Wygrana Crewmate'ów. | TOU Mira |

## Crewmate — ukrywanie

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Chameleon](IntegratedTownOfUs/Roles/HideAndSeek/Hider/HnsChameleonRole.cs) | Stań się na chwilę niewidzialny, aby ukryć się przed szukającym. | Wygrana Crewmate'ów. | TOU Mira |

## Crewmate — śledcze

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Analyst](Roles/AnalystRole.cs) | Po meetingach dostajesz prywatne raporty o żywych graczach. Host może ustawić częstotliwość, włączyć raport na start i ukryć liczbę Neutrali. | Wygrana Crewmate'ów. | MTOU |
| [Aurial](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/AurialRole.cs) | Wykrywaj użycie umiejętności w pobliżu. Zielona strzałka oznacza Crewmate, czerwona Impostora lub Neutrala. | Wygrana Crewmate'ów. | TOU Mira |
| [Exorcist](Roles/ExorcistRole.cs) | Zbierz wymaganą w ustawieniach liczbę ciał, aby użyć modlitwy. Modlitwa ujawnia na meetingu dwóch podejrzanych (zabójcę i przynętę) oraz rolę zabójcy. | Wygrana Crewmate'ów. | MTOU |
| [Forensic](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/ForensicRole.cs) | Badaj miejsca zbrodni i sprawdzaj graczy pod kątem śladów ich obecności. | Wygrana Crewmate'ów. | TOU Mira |
| [Investigator](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/InvestigatorRole.cs) | Śledź ślady stóp. Niewidzialni gracze ich nie zostawiają. | Wygrana Crewmate'ów. | TOU Mira |
| [Lookout](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/LookoutRole.cs) | Obserwuj graczy, a na meetingu dowiedz się, kto lub jakie role wchodziły z nimi w interakcje. | Wygrana Crewmate'ów. | TOU Mira |
| [Medium](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/MediumRole.cs) | Opuść ciało, przechodź przez ściany i widź duchy. Twoje ciało pozostaje podatne na zabicie. | Wygrana Crewmate'ów. | TOU Mira |
| [Mystic](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/MysticRole.cs) | Otrzymuj powiadomienia o śmierci i strzałki do ciał. | Wygrana Crewmate'ów. | TOU Mira |
| [Seer](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/SeerRole.cs) | Sprawdź gracza, aby ujawnić jego frakcję. | Wygrana Crewmate'ów. | TOU Mira |
| [Snitch](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/SnitchRole.cs) | Wykonaj zadania, aby ujawnić Impostorów. Pod koniec zadań oni też cię zobaczą. Opcjonalna ochrona do momentu ujawnienia. | Wygrana Crewmate'ów. | TOU Mira |
| [Sonar](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/SonarRole.cs) | Śledź graczy za pomocą strzałek. | Wygrana Crewmate'ów. | TOU Mira |
| [Spy](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/SpyRole.cs) | W Admin widzisz kolory graczy zamiast samej ich liczby w pomieszczeniach. | Wygrana Crewmate'ów. | TOU Mira |
| [Trapper](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateInvestigative/TrapperRole.cs) | Stawiaj pułapki, aby na meetingu poznać role graczy, którzy przez nie przeszli. | Wygrana Crewmate'ów. | TOU Mira |
| [Enigma](Roles/EnigmaRole.cs) | Wykonuj wybrane misje śledcze, badaj podejrzanych i zachowuj postęp między spotkaniami, aby ujawnić ukrytego zabójcę. | Wygrana Crewmate'ów. | MTOU |

## Crewmate — zabijające

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Composter](Roles/ComposterRole.cs) | Stawiaj niewidzialne jednorazowe pułapki. Pierwszy inny gracz, który w nie wejdzie, ginie. | Wygrana Crewmate'ów. | MTOU |
| [Deputy](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/DeputyRole.cs) | Obserwuj gracza. Jeśli zginie, spróbuj zastrzelić jego zabójcę na meetingu. Błędna próba nikogo nie zabija. | Wygrana Crewmate'ów. | ToU, przerobiona rola |
| [Furas](Roles/FurasRole.cs) | Ustawiaj punkty odrodzenia i steruj petem, aby atakować. Twoje ciało pozostaje bezbronne. Zabicie Crewmate'a może pozbawić cię umiejętności. | Wygrana Crewmate'ów. | MTOU |
| [Hunter](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/HunterRole.cs) | Śledź gracza. Kiedy użyje umiejętności, możesz go zabić. Zabicie złapanego Crewmate'a powoduje odejście po meetingu. | Wygrana Crewmate'ów. | ToU, przerobiona rola |
| [Officer](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/OfficerRole.cs) | Ładuj ograniczoną amunicję i strzelaj do podejrzanych. Błędny strzał ma konsekwencje. | Wygrana Crewmate'ów. | ToU, przerobiona rola |
| [Sheriff](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/SheriffRole.cs) | Strzelaj do podejrzanych złych graczy. Zabicie Crewmate'a może cię zabić lub pozbawić broni. | Wygrana Crewmate'ów. | ToU, przerobiona rola |
| [Veteran](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/VeteranRole.cs) | Włącz czujność, aby zabić osoby wchodzące z tobą w interakcje. | Wygrana Crewmate'ów. | TOU Mira |
| [Vigilante](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateKilling/VigilanteRole.cs) | Odgaduj role na meetingu. Trafienie zabija cel, a pomyłka może kosztować cię życie, chyba że chroni cię Safe Shot. | Wygrana Crewmate'ów. | TOU Mira |

## Crewmate — specjalne

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Bandit](Roles/BanditRole.cs) | Wybierz cel i po następnym meetingu pożycz jego rolę. Oddasz ją po kolejnym meetingu. Pozostajesz Crewmate'em. | Wygrana Crewmate'ów. | MTOU |
| [Jailor](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/JailorRole.cs) | Uwięź gracza, przesłuchaj go na prywatnym czacie i zdecyduj o egzekucji na meetingu. | Wygrana Crewmate'ów. | ToU, przerobiona rola |
| [Mayor](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/MayorRole.cs) | Ujawnij swoją rolę wszystkim i zyskaj dodatkowe głosy. | Wygrana Crewmate'ów. | TOU Mira |
| [Monarch](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/MonarchRole.cs) | Nadaj graczom tytuł Knight, zwiększając ich siłę głosu. Po wykorzystaniu wszystkich nadań otrzymasz dodatkowy głos, jeśli co najmniej jeden cel był Crewmate'em. | Wygrana Crewmate'ów. | TOU Mira |
| [Necromancer](Roles/NecromancerRole.cs) | Przejmij kontrolę nad ciałem, aby zaatakować, lub wyślij je w stronę zabójcy. Spotkanie kończy działanie zdolności ciała. Zabicie Crewmate'a może trwale zablokować Kill. | Wygrana Crewmate'ów. | MTOU |
| [Politician](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/PoliticianRole.cs) | Przekonaj połowę Crewmate'ów, aby ujawnić się jako Mayor. | Wygrana Crewmate'ów. | TOU Mira |
| [Prosecutor](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/ProsecutorRole.cs) | Wymuś wyrzucenie dodatkowymi głosami i zobacz, kto na kogo głosował. | Wygrana Crewmate'ów. | TOU Mira |
| [Swapper](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/SwapperRole.cs) | Zamień głosy oddane na dwóch graczy podczas meetingu. | Wygrana Crewmate'ów. | TOU Mira |
| [Time Lord](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmatePower/TimeLordRole.cs) | Cofnij ostatnie ruchy graczy. Zależnie od ustawień cofnięcie może wywołać losową śmierć. | Wygrana Crewmate'ów. | TOU Mira |

## Crewmate — ochronne

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Altruist](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateProtective/AltruistRole.cs) | Wskrześ martwych Crewmate'ów. Ty i wskrzeszeni nie możecie zwoływać meetingów awaryjnych. | Wygrana Crewmate'ów. | TOU Mira |
| [Cleric](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateProtective/ClericRole.cs) | Usuwaj szkodliwe efekty lub stawiaj bariery blokujące interakcje. | Wygrana Crewmate'ów. | ToU, przerobiona rola |
| [Doctor](Roles/DoctorRole.cs) | Osłaniaj graczy i oznaczaj żywych Crewmate'ów, aby odblokować Reveal. Zbyt wczesne ujawnienie blokuje oznaczanie na rundę. Doktora można zawsze wyrzucić przez głosowanie. | Wygrana Crewmate'ów. | MTOU |
| [Medic](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateProtective/MedicRole.cs) | Daj graczowi tarczę ochronną. | Wygrana Crewmate'ów. | ToU, przerobiona rola |
| [Mirrorcaster](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateProtective/MirrorcasterRole.cs) | Chroń gracza lustrem. Zablokowany bezpośredni atak pozwala użyć Unleash przeciw innej osobie. | Wygrana Crewmate'ów. | ToU, przerobiona rola |
| [Oracle](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateProtective/OracleRole.cs) | Uzyskuj wyznania lub chroń graczy przed umiejętnościami na meetingu. Twoja śmierć może ujawnić wyznanie. | Wygrana Crewmate'ów. | TOU Mira |
| [Warden](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateProtective/WardenRole.cs) | Wzmacniaj graczy, aby blokować interakcje poza meetingiem. | Wygrana Crewmate'ów. | ToU, przerobiona rola |

## Crewmate — wsparcie

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Barkeeper](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateSupport/BarkeeperRole.cs) | Rozdawaj drinki blokujące umiejętności. Rozlane drinki mogą zmieniać prędkość. | Wygrana Crewmate'ów. | TOU Mira |
| [Engineer](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateSupport/EngineerTouRole.cs) | Naprawiaj sabotaże zdalnie i korzystaj z ventów. | Wygrana Crewmate'ów. | TOU Mira |
| [Imitator](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateSupport/ImitatorRole.cs) | Skopiuj rolę martwego Crewmate'a. Niektóre role są ograniczone, gdy żyje kilku Imitatorów. | Wygrana Crewmate'ów. | TOU Mira |
| [Plumber](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateSupport/PlumberRole.cs) | Zabezpieczaj venty gwoździami i wypłukuj z nich graczy. | Wygrana Crewmate'ów. | ToU, przerobiona rola |
| [Sentry](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateSupport/SentryRole.cs) | Stawiaj klasyczne kamery lub montuj je na graczach. Oglądaj obraz na przenośnym monitorze. Kamery na graczach okresowo tracą sygnał. | Wygrana Crewmate'ów. | TOU Mira |
| [Transporter](IntegratedTownOfUs/Roles/Classic/Crewmate/CrewmateSupport/TransporterRole.cs) | Zamień pozycje dwóch graczy, żywych lub martwych. | Wygrana Crewmate'ów. | TOU Mira |
| [Wladca](Roles/WladcaRole.cs) | Empower zwiększa czasowo widzenie i odporność na Lights oraz Comms zgodnie z ustawieniami. | Wygrana Crewmate'ów. | MTOU |
| [Mechanic](Roles/MechanicRole.cs) | Użyj Tune Up na graczu w standardowym zasięgu, aby stopniowo skrócić jego cooldowny umiejętności. | Wygrana Crewmate'ów. Opóźnienie aktywacji i czas skracania można ustawić osobno. | MTOU |

## Pozostałe role

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Spectator](IntegratedTownOfUs/Roles/Other/SpectatorRole.cs) | Obserwuj rozgrywkę bez uczestniczenia w niej. | Obserwacja gry. | TOU Mira |

## Impostor — maskowanie

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Eclipsal](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorConcealing/EclipsalRole.cs) | Ogranicz widoczność pozostałych graczy. | Wygrana Impostorów. | TOU Mira |
| [Escapist](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorConcealing/EscapistRole.cs) | Oznacz miejsce, a następnie teleportuj się do niego. | Wygrana Impostorów. | TOU Mira |
| [Grenadier](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorConcealing/GrenadierRole.cs) | Rzuć granat błyskowy, aby oślepić pobliskich graczy. | Wygrana Impostorów. | TOU Mira |
| [Morphling](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorConcealing/MorphlingRole.cs) | Pobierz próbkę gracza, a następnie skopiuj jego wygląd. | Wygrana Impostorów. | TOU Mira |
| [Swooper](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorConcealing/SwooperRole.cs) | Stań się na chwilę niewidzialny, aby podejść do graczy lub uciec. | Wygrana Impostorów. | TOU Mira |
| [Venerer](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorConcealing/VenererRole.cs) | Kolejne zabójstwa ulepszają moce: kamuflaż, sprint i zamrożenie pobliskich graczy. | Wygrana Impostorów. | TOU Mira |

## Impostor — zabijające

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Ambusher](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorKilling/AmbusherRole.cs) | Śledź gracza, a następnie zaskocz kogoś w jego pobliżu. Skuteczny atak ma osobny konfigurowalny cooldown. | Wygrana Impostorów. | TOU Mira |
| [Bomber](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorKilling/BomberRole.cs) | Stawiaj bomby, które po opóźnieniu zabijają graczy w zasięgu. | Wygrana Impostorów. | TOU Mira |
| [Parasite](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorKilling/ParasiteRole.cs) | Steruj zainfekowanym graczem, a następnie zostaw go, aby zginął z dala od ciebie. | Wygrana Impostorów. | TOU Mira |
| [Scavenger](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorKilling/ScavengerRole.cs) | Zabijaj wskazane cele, aby skrócić cooldown. Zabicie innych go wydłuża. | Wygrana Impostorów. | TOU Mira |
| [Warlock](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorKilling/WarlockRole.cs) | Rzuć klątwę na gracza, a następnie zabij kogoś w jego pobliżu. | Wygrana Impostorów. | TOU Mira |
| [Cowboy](Roles/CowboyRole.cs) | Wyceluj i zastrzel widocznego gracza przed końcem odliczania. Ściany i tarcze blokują strzały. | Wygrana Impostorów. | MTOU |

## Impostor — specjalne

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Ambassador](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorPower/AmbassadorRole.cs) | Przeszkalaj Impostorów na inne dozwolone role. | Wygrana Impostorów. | TOU Mira |
| [Herbalist](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorPower/HerbalistRole.cs) | Używaj roślin do ujawniania ról, dezorientowania graczy lub ochrony celu. | Wygrana Impostorów. | ToU, przerobiona rola |
| [Hugger](Roles/HuggerRole.cs) | Zabijaj przytuleniem. Na meetingach możesz raz zabić nie-Impostora i raz nadać Impostorowi Double Shot. | Wygrana Impostorów. | MTOU |
| [Puppeteer](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorPower/PuppeteerRole.cs) | Przejmij kontrolę nad graczem i zmuś go do ataku. | Wygrana Impostorów. | TOU Mira |
| [Spellslinger](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorPower/SpellslingerRole.cs) | Oznaczaj graczy klątwami, a po oznaczeniu pozostałych celów aktywuj Hex Bomb. | Wygrana Impostorów. | TOU Mira |
| [Sweets](Roles/SweetsRole.cs) | Dawaj kwiaty graczom spoza Impostorów. Pollinate daje szansę zabicia każdego odbiorcy. Kwiaty się resetują. | Wygrana Impostorów. | MTOU |
| [Traitor](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorPower/TraitorRole.cs) | Dołącz do Impostorów, gdy zginą pierwotni Impostorzy. | Wygrana Impostorów. | TOU Mira |

## Impostor — szukający

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Camouflager](IntegratedTownOfUs/Roles/HideAndSeek/Seeker/HnsCamouflagerRole.cs) | Upodobnij się do ukrywających się graczy podczas polowania. | Wygrana Impostorów. | TOU Mira |

## Impostor — wsparcie

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Blackmailer](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorSupport/BlackmailerRole.cs) | Ucisz gracza na najbliższym meetingu. | Wygrana Impostorów. | TOU Mira |
| [Bootlegger](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorSupport/BootleggerRole.cs) | Podaj drinka, aby zablokować umiejętności gracza. | Wygrana Impostorów. | TOU Mira |
| [Hypnotist](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorSupport/HypnotistRole.cs) | Hipnotyzuj graczy, a następnie uruchom Mass Hysteria, aby zniekształcić ich widzenie. | Wygrana Impostorów. | TOU Mira |
| [Janitor](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorSupport/JanitorRole.cs) | Czyść ciała, aby nie można ich było zgłosić. | Wygrana Impostorów. | TOU Mira |
| [Manipulator](Roles/ManipulatorRole.cs) | Użyj tabletu, aby zmusić gracza do zabójstwa lub śmierci. Obserwuj go bez ruchu. Zabójstwo liczy się jako twoje. | Wygrana Impostorów. | MTOU |
| [Miner](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorSupport/MinerRole.cs) | Umieszczaj połączone venty na mapie. | Wygrana Impostorów. | TOU Mira |
| [Undertaker](IntegratedTownOfUs/Roles/Classic/Impostor/ImpostorSupport/UndertakerRole.cs) | Przeciągaj i ukrywaj ciała. | Wygrana Impostorów. | TOU Mira |

## Neutral — duchy

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Spectre](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralAfterlife/SpectreRole.cs) | Wykonaj zadania jako duch, aby wygrać samodzielnie. | Ukończ zadania ducha. | ToU, przerobiona rola |

## Neutral — pokojowe

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Amnesiac](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralBenign/AmnesiacRole.cs) | Przejmij rolę martwego gracza. Opcjonalnie wygraj z Crewmate'ami, jeśli nie przejmiesz żadnej roli. | Warunek przejętej roli lub wygrana Crewmate'ów zgodnie z ustawieniami. | TOU Mira |
| [Dirtek](Roles/SoulguardRole.cs) | Chroń przydzielony cel podczas swojego życia. Twoja śmierć zabija cel. Widzisz jego oznaczenie i możesz pisać do niego prywatnie. | Przeżyj razem ze swoim celem. | MTOU |
| [Fairy](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralBenign/FairyRole.cs) | Chroń przydzielony cel i podziel jego zwycięstwo. | Twój cel wygrywa. | ToU, przerobiona rola |
| [Mercenary](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralBenign/MercenaryRole.cs) | Przekupuj graczy, aby zyskać dostęp do ich warunków zwycięstwa. | Wygrana przez przekupionego gracza. | TOU Mira |
| [Survivor](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralBenign/SurvivorRole.cs) | Sprawdzaj graczy, poznając ich kategorię roli na meetingu. Dołącz do drużyny Impostorów lub uprawnionego Neutrala. | Przeżyj lub wygraj z drużyną, do której dołączysz. | TOU Mira |
| [Dictator](Roles/DictatorRole.cs) | Kradnij głosy i przekierowuj je na swój wybór podczas meetingów aż do śmierci.  Kradzież aktywuje się po konfigurowalnym opóźnieniu. | Wygrywa gracz, któremu skradłeś głos. | MTOU |

## Neutral — złe

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Doomsayer](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralEvil/DoomsayerRole.cs) | Odgadnij wystarczającą liczbę ról. | Odgadnij wymaganą liczbę ról. | TOU Mira |
| [Executioner](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralEvil/ExecutionerRole.cs) | Doprowadź do wyrzucenia celu. Zależnie od ustawień możesz otrzymać nowy cel lub zostać Amnesiaciem w pierwszej rundzie. | Doprowadź do wyrzucenia celu. | ToU, przerobiona rola |
| [Gambler](Roles/GamblerRole.cs) | Oznaczaj graczy na meetingach. Pierwsza śmierć aktywnego celu w kolejnej rundzie daje strzał Cash Out. | Po wymaganej liczbie zabójstw Cash Out wybierz zakończenie gry z wygraną, wygraną z innymi albo brak wygranej. Wymaganie automatycznie maleje wraz z liczbą żywych graczy. | MTOU |
| [Jester](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralEvil/JesterRole.cs) | Doprowadź do swojego wyrzucenia podczas głosowania. | Doprowadź do własnego wyrzucenia. | ToU, przerobiona rola |
| [Papetir](Roles/PapetirRole.cs) | Twórz papierowe ciała. Gracze zgłaszający ich wystarczająco dużo zostają przeklęci. Twoja śmierć zdejmuje klątwę. | Po wymaganej liczbie ofiar wybierz zakończenie gry z wygraną, wygraną z innymi albo brak wygranej. Wymaganie automatycznie maleje wraz z liczbą żywych graczy. Opcjonalne ustawienie pozwala wygrać z innymi po osiągnięciu obniżonego progu. | MTOU |
| [Soul Collector](SoulImport/Roles/SoulCollectorRole.cs) | Oznaczaj pobliskich graczy i zbieraj ich dusze po śmierci. Host synchronizuje zebrane dusze oraz dodatkową duszę za żywych oznaczonych na spotkaniu. | Zbierz wymaganą liczbę dusz i przemień się w Death. Wymaganie automatycznie maleje wraz z liczbą żywych graczy. | TOU Mira 1.8.0, dostarczona DLL |
| [Death](SoulImport/Roles/DeathRole.cs) | Przemień się z Soul Collectora. Przeżyj spotkanie, aby wygrać zgodnie z ustawionymi następstwami. W ustawieniach Soul Collectora można pozwolić Assassinowi odgadnąć rolę Death. | Przeżyj spotkanie po przemianie. Wyrzucenie, także przez Prosecutora, odbiera szansę na wygraną. | TOU Mira 1.8.0, dostarczona DLL |

## Neutral — zabijające

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Pelican](Roles/PelicanRole.cs) | Wybierz pobliski cel, po czym możesz odejść. Połknięci gracze zostają spowolnieni. Osiągnięcie wymaganej liczby w rundzie zabija ich na meetingu. Twoja śmierć ich uwalnia. | Standardowy warunek Neutral Killing. Wymaganie automatycznie maleje wraz z liczbą żywych graczy. | MTOU |
| [Arsonist](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/ArsonistRole.cs) | Oblewaj graczy łatwopalną substancją, a potem podpal oznaczone cele. | Podpal wymaganą liczbę ocalałych. | TOU Mira |
| [Barszcz](Roles/BarszczRole.cs) | Po zabójstwie zamień się z najdalszym żywym graczem i ujawnij ciało strzałką wszystkim. | Pozostań ostatnim żywym zabójcą. | MTOU |
| [Glitch](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/GlitchRole.cs) | Hakuj graczy, aby blokować umiejętności, lub naśladuj ich wygląd. | Pozostań ostatnim żywym zabójcą. | TOU Mira |
| [Juggernaut](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/JuggernautRole.cs) | Każde zabójstwo skraca cooldown zabijania. | Pozostań ostatnim żywym zabójcą. | TOU Mira |
| [Medusa](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/MedusaRole.cs) | Zamieniaj atakujących w kamień i ukrywaj ich ciała jako posągi. | Pozostań ostatnim żywym zabójcą. | TOU Mira |
| [Pestilence](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/PestilenceRole.cs) | Zabijaj jako przemieniony Plaguebearer. Ochrona przed odgadywaniem zależy od ustawień. | Pozostań ostatnim żywym zabójcą. | TOU Mira |
| [Plaguebearer](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/PlaguebearerRole.cs) | Zainfekuj wszystkich, aby przemienić się w Pestilence. | Przemień się i wygraj jako Pestilence. | TOU Mira |
| [Vampire](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/VampireRole.cs) | Zabijaj lub nawracaj uprawnionych graczy, budując frakcję wampirów. | Wampiry pozostają ostatnimi zabójcami. | TOU Mira |
| [Werewolf](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralKilling/WerewolfRole.cs) | Włącz Rampage, aby uzyskać możliwość zabijania. | Pozostań ostatnim żywym zabójcą. | TOU Mira |

## Neutral — niezależne

| Rola | Umiejętność | Cel | Pochodzenie |
|---|---|---|---|
| [Chef](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralOutlier/ChefRole.cs) | Gotuj ciała i podawaj wystarczającą liczbę porcji. | Po wymaganej liczbie porcji wybierz zakończenie gry z wygraną, wygraną z innymi albo brak wygranej. | TOU Mira |
| [Inquisitor](IntegratedTownOfUs/Roles/Classic/Neutral/NeutralOutlier/InquisitorRole.cs) | Zlokalizuj graczy mających wyznaczone role i zabij ich. Zabicie niewłaściwego celu odbiera Vanquish. | Wszyscy heretycy giną. | ToU, przerobiona rola |
| [Gravedigger](Roles/GravediggerRole.cs) | Zakopuj pobliskie ciała. Na meetingu możesz zamiast tego na stałe przejąć jedną z zakopanych ról. | Po wymaganej liczbie pochówków ustawienie pozwala wygrać, zakończyć grę i wygrać, nic nie robić lub przejąć zakopaną rolę z zachowaną wygraną Gravediggera. Wymaganie automatycznie maleje wraz z liczbą żywych graczy. Opcjonalne ustawienie pozwala wygrać z innymi po osiągnięciu obniżonego progu. | MTOU |
| [Loan Shark](Roles/LoanSharkRole.cs) | Daj pobliskim graczom po jednej pożyczce prędkości do meetingu. Każdy odbiorca, który przeżyje do meetingu, spłaca pożyczkę. | Po wymaganej liczbie spłat ustawienie pozwala zakończyć grę i wygrać, dołączyć do końcowych zwycięzców bez kończenia gry lub nie otrzymać wygranej. Umiejętność aktywuje się po konfigurowalnym opóźnieniu. Wymaganie automatycznie maleje wraz z liczbą żywych graczy. | MTOU |
