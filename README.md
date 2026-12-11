<p align="center">
  <img src="logo/logo.png" width="140" alt="WoTB Aim Switcher">
</p>

<h1 align="center">WoTB Aim Switcher</h1>

<p align="center">Your own crosshair in World of Tanks Blitz (PC) in one click<br>
Свой прицел в World of Tanks Blitz (PC) в один клик<br>
Свій приціл у World of Tanks Blitz (PC) в один клік</p>

<p align="center"><a href="#english">English</a> · <a href="#русский">Русский</a> · <a href="#українська">Українська</a></p>

---

## English

A Windows program that changes the crosshair in World of Tanks Blitz (Steam version). The interface is available in English, Russian and Ukrainian.

- 8 ready-made crosshairs.
- Editor for your own: dot, cross and A-shaped reticle in any combination.
- Solid, dashed or dotted aiming circle.
- Any colors, sizes and thickness, optional black outline.
- Restore the default crosshair at any time.

![Main window](docs/main-en.png)

![Crosshair editor](docs/editor-en.png)

### Install in 3 steps

1. Download the zip from the **Releases** page and unpack it anywhere.
2. Close the game and run `AimSwitcher.exe`. On the first run it offers to save a copy of the original crosshair files. **Make sure the game currently has the default crosshair** (if in doubt, verify the integrity of game files in Steam).
3. Click a crosshair card and start the game.

**Windows SmartScreen shows a warning** — click **More info → Run anyway**. It appears because the program has no paid code signature. You can compare the SHA-256 of the zip with the one in the release notes:

```powershell
Get-FileHash .\archive_name.zip -Algorithm SHA256
```

### Restoring the default crosshair

- In the program, click the **Default game crosshair** card (the last one).
- Or in Steam: right-click the game → **Properties** → **Installed Files** → **Verify integrity of game files**.

### FAQ

**The program cannot find the game.** Click "Game folder…" and pick the `World of Tanks Blitz` folder that contains `Data`.

**Windows does not allow changing the files.** Right-click the program → "Run as administrator".

**The crosshair disappeared after a game update.** The update restored the default files. Run the program and install the crosshair again. If it says the game files have changed, agree only if the game currently has the default crosshair. Open your own crosshairs in the editor (✎) and save them again.

**I ran it the first time with another mod installed.** Close the program, verify the game files in Steam, delete the `Originals` folder and the `Data` folders inside `Presets`, then start the program again.

**How do I edit or delete a crosshair?** The ✎ icon on a card opens the editor (built-in ones are saved as a copy). The ✕ icon deletes a crosshair you created.

**The crosshair in game differs from the preview.** The preview is approximate: in game the circle changes size while aiming.

### Disclaimer

This is a cosmetic mod: it only changes the crosshair images and layout. It is an unofficial program, not affiliated with the developer or publisher of the game. **Use it at your own risk.**

Neither the repository nor the archive contains game files: the program takes what it needs from your installed copy.

### Building from source

All you need is Windows with .NET Framework 4 (it already includes the `csc.exe` compiler).

```bat
git clone https://github.com/inuzuk1/WoTB-Aim-Switcher.git
cd WoTB-Aim-Switcher
source\build.bat
```

`AimSwitcher.exe` appears in the root folder. To publish a release, push a tag like `v1.0.0` and GitHub Actions builds the archive.

---

## Русский

Программа для Windows, которая меняет прицел в World of Tanks Blitz (версия из Steam). Интерфейс на английском, русском и украинском.

- 8 готовых прицелов.
- Редактор своих: точка, крестик, А-образное перекрестие в любых сочетаниях.
- Круг сведения сплошной, штрихами или точками.
- Любые цвета, размеры и толщина, чёрная обводка.
- Стандартный прицел возвращается в любой момент.

![Главное окно](docs/main-ru.png)

![Редактор прицела](docs/editor-ru.png)

### Установка в 3 шага

1. Скачай zip-архив со страницы **Releases** и распакуй в любую папку.
2. Закрой игру и запусти `AimSwitcher.exe`. При первом запуске программа предложит сохранить копию оригинальных файлов прицела. **Убедись, что в игре сейчас стандартный прицел** (если сомневаешься — проверь целостность файлов в Steam).
3. Нажми на карточку прицела и запускай игру.

**Windows SmartScreen предупреждает** — нажми **«Подробнее» → «Выполнить в любом случае»**. Предупреждение появляется потому, что у программы нет платной цифровой подписи. Контрольную сумму SHA-256 архива можно сверить с той, что указана в описании релиза:

```powershell
Get-FileHash .\имя_архива.zip -Algorithm SHA256
```

### Как вернуть стандартный прицел

- В программе нажми на карточку **«Стандартный прицел игры»** (последняя).
- Или в Steam: правой кнопкой по игре → **Свойства** → **Установленные файлы** → **Проверить целостность файлов игры**.

### Вопросы и ответы

**Программа не находит игру.** Нажми «Папка игры…» и выбери папку `World of Tanks Blitz`, внутри которой есть `Data`.

**Windows не даёт менять файлы.** Запусти программу правой кнопкой → «Запуск от имени администратора».

**После обновления игры прицел пропал.** Обновление вернуло стандартные файлы. Запусти программу и установи прицел снова. Если она сообщит, что файлы игры изменились, соглашайся только тогда, когда в игре стоит стандартный прицел. Свои прицелы после обновления открой в редакторе (✎) и сохрани заново.

**Первый запуск был с уже установленным модом.** Закрой программу, проверь целостность файлов в Steam, удали папку `Originals` и папки `Data` внутри `Presets`, запусти программу снова.

**Как изменить или удалить прицел?** Значок ✎ на карточке открывает редактор (готовые прицелы сохраняются копией). Значок ✕ удаляет прицел, созданный тобой.

**Прицел в игре отличается от предпросмотра.** Предпросмотр приблизительный: в игре круг меняет размер при сведении.

### Предупреждение

Мод косметический: меняет только картинки и разметку прицела. Это неофициальная программа, она не связана с разработчиком и издателем игры. **Используешь на свой риск.**

В репозитории и архиве нет файлов игры: всё нужное программа берёт из твоей установленной копии.

### Сборка из исходников

Нужна только Windows с .NET Framework 4 (компилятор `csc.exe` уже входит в него).

```bat
git clone https://github.com/inuzuk1/WoTB-Aim-Switcher.git
cd WoTB-Aim-Switcher
source\build.bat
```

Готовый `AimSwitcher.exe` появится в корне папки. Чтобы выпустить релиз, отправь тег вида `v1.0.0` — GitHub Actions соберёт архив сам.

---

## Українська

Програма для Windows, яка змінює приціл у World of Tanks Blitz (версія зі Steam). Інтерфейс англійською, російською та українською.

- 8 готових прицілів.
- Редактор власних: крапка, хрестик, А-подібне перехрестя в будь-яких поєднаннях.
- Коло зведення суцільне, штрихами або крапками.
- Будь-які кольори, розміри та товщина, чорна обводка.
- Стандартний приціл можна повернути будь-коли.

![Головне вікно](docs/main-uk.png)

![Редактор прицілу](docs/editor-uk.png)

### Встановлення за 3 кроки

1. Завантаж zip-архів зі сторінки **Releases** і розпакуй у будь-яку теку.
2. Закрий гру та запусти `AimSwitcher.exe`. Під час першого запуску програма запропонує зберегти копію оригінальних файлів прицілу. **Переконайся, що в грі зараз стандартний приціл** (якщо сумніваєшся — перевір цілісність файлів у Steam).
3. Натисни на картку прицілу та запускай гру.

**Windows SmartScreen попереджає** — натисни **«Докладніше» → «Все одно запустити»**. Попередження з'являється тому, що програма не має платного цифрового підпису. Контрольну суму SHA-256 архіву можна звірити з тією, що вказана в описі релізу:

```powershell
Get-FileHash .\назва_архіву.zip -Algorithm SHA256
```

### Як повернути стандартний приціл

- У програмі натисни на картку **«Стандартний приціл гри»** (остання).
- Або в Steam: правою кнопкою по грі → **Властивості** → **Встановлені файли** → **Перевірити цілісність файлів гри**.

### Запитання та відповіді

**Програма не знаходить гру.** Натисни «Тека гри…» і вибери теку `World of Tanks Blitz`, усередині якої є `Data`.

**Windows не дозволяє змінювати файли.** Запусти програму правою кнопкою → «Запуск від імені адміністратора».

**Після оновлення гри приціл зник.** Оновлення повернуло стандартні файли. Запусти програму та встанови приціл знову. Якщо вона повідомить, що файли гри змінилися, погоджуйся лише тоді, коли в грі стоїть стандартний приціл. Власні приціли після оновлення відкрий у редакторі (✎) і збережи заново.

**Перший запуск був із уже встановленим модом.** Закрий програму, перевір цілісність файлів у Steam, видали теку `Originals` і теки `Data` всередині `Presets`, запусти програму знову.

**Як змінити або видалити приціл?** Значок ✎ на картці відкриває редактор (готові приціли зберігаються копією). Значок ✕ видаляє приціл, створений тобою.

**Приціл у грі відрізняється від попереднього перегляду.** Перегляд приблизний: у грі коло змінює розмір під час зведення.

### Попередження

Мод косметичний: змінює лише картинки та розмітку прицілу. Це неофіційна програма, вона не пов'язана з розробником і видавцем гри. **Використовуєш на власний ризик.**

У репозиторії та архіві немає файлів гри: усе потрібне програма бере з твоєї встановленої копії.

### Збірка з вихідного коду

Потрібна лише Windows із .NET Framework 4 (компілятор `csc.exe` уже входить до нього).

```bat
git clone https://github.com/inuzuk1/WoTB-Aim-Switcher.git
cd WoTB-Aim-Switcher
source\build.bat
```

Готовий `AimSwitcher.exe` з'явиться в корені теки. Щоб випустити реліз, надішли тег на кшталт `v1.0.0` — GitHub Actions збере архів сам.

---

## License

[MIT](LICENSE)
