<p align="center">
  <img src="logo/logo.png" width="140" alt="WoTB Aim Switcher">
</p>

<h1 align="center">WoTB Aim Switcher</h1>

<p align="center">Свой прицел в World of Tanks Blitz (PC) в один клик<br>
Your own crosshair in World of Tanks Blitz (PC) in one click</p>

<p align="center"><a href="#русский">Русский</a> · <a href="#english">English</a></p>

---

## Русский

Программа для Windows, которая меняет прицел в World of Tanks Blitz (версия из Steam). Интерфейс на русском, украинском и английском.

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
3. Нажми на прицел в списке и запускай игру.

**Windows SmartScreen предупреждает** — нажми **«Подробнее» → «Выполнить в любом случае»**. Предупреждение появляется потому, что у программы нет платной цифровой подписи. Контрольную сумму SHA-256 архива можно сверить с той, что указана в описании релиза:

```powershell
Get-FileHash .\имя_архива.zip -Algorithm SHA256
```

### Как вернуть стандартный прицел

- В программе выбери **«Стандартный прицел игры»** в конце списка.
- Или в Steam: правой кнопкой по игре → **Свойства** → **Установленные файлы** → **Проверить целостность файлов игры**.

### Вопросы и ответы

**Программа не находит игру.** Нажми «Папка игры…» и выбери папку `World of Tanks Blitz`, внутри которой есть `Data`.

**Windows не даёт менять файлы.** Запусти программу правой кнопкой → «Запуск от имени администратора».

**После обновления игры прицел пропал.** Обновление вернуло стандартные файлы. Запусти программу и установи прицел снова. Если она сообщит, что файлы игры изменились, соглашайся только тогда, когда в игре стоит стандартный прицел. Свои прицелы после обновления открой в редакторе (✎) и сохрани заново.

**Первый запуск был с уже установленным модом.** Закрой программу, проверь целостность файлов в Steam, удали папку `Originals` и папки `Data` внутри `Presets`, запусти программу снова.

**Как изменить или удалить прицел?** Значок ✎ в строке открывает редактор (готовые прицелы сохраняются копией). Значок ✕ удаляет прицел, созданный тобой.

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

## English

A Windows program that changes the crosshair in World of Tanks Blitz (Steam version). The interface is available in Russian, Ukrainian and English.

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
3. Click a crosshair in the list and start the game.

**Windows SmartScreen shows a warning** — click **More info → Run anyway**. It appears because the program has no paid code signature. You can compare the SHA-256 of the zip with the one in the release notes:

```powershell
Get-FileHash .\archive_name.zip -Algorithm SHA256
```

### Restoring the default crosshair

- In the program, pick **Default game crosshair** at the bottom of the list.
- Or in Steam: right-click the game → **Properties** → **Installed Files** → **Verify integrity of game files**.

### FAQ

**The program cannot find the game.** Click "Game folder…" and pick the `World of Tanks Blitz` folder that contains `Data`.

**Windows does not allow changing the files.** Right-click the program → "Run as administrator".

**The crosshair disappeared after a game update.** The update restored the default files. Run the program and install the crosshair again. If it says the game files have changed, agree only if the game currently has the default crosshair. Open your own crosshairs in the editor (✎) and save them again.

**I ran it the first time with another mod installed.** Close the program, verify the game files in Steam, delete the `Originals` folder and the `Data` folders inside `Presets`, then start the program again.

**How do I edit or delete a crosshair?** The ✎ icon opens the editor (built-in ones are saved as a copy). The ✕ icon deletes a crosshair you created.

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

## License

[MIT](LICENSE)
