// WoTB Aim Switcher: переключает наборы файлов прицела в папке World of Tanks Blitz.
// Рядом с exe: Presets\<название>\Data\... , Presets\<название>\preview.png , Originals\Data\...
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;

namespace AimSwitcher
{
    // Тексты интерфейса: русский, украинский, английский.
    static class L
    {
        public static readonly string[] Codes = { "ru", "uk", "en" };
        public static readonly string[] Names = { "Русский", "Українська", "English" };
        public static int Lang = 0;

        static readonly Dictionary<string, string[]> texts = new Dictionary<string, string[]>
        {
            { "title", new[] { "Переключатель прицелов — WoT Blitz", "Перемикач прицілів — WoT Blitz", "Crosshair Switcher — WoT Blitz" } },
            { "folderButton", new[] { "Папка игры…", "Тека гри…", "Game folder…" } },
            { "heading", new[] { "Переключатель прицелов", "Перемикач прицілів", "Crosshair Switcher" } },
            { "about", new[] {
                "Программа меняет прицел в World of Tanks Blitz одним нажатием. Выбери готовый из списка или собери свой: точка, крестик, А-образный, любые цвета. Стандартный прицел можно вернуть в любой момент.",
                "Програма змінює приціл у World of Tanks Blitz одним натисканням. Вибери готовий зі списку або склади свій: крапка, хрестик, А-подібний, будь-які кольори. Стандартний приціл можна повернути будь-коли.",
                "Changes the crosshair in World of Tanks Blitz with one click. Pick a ready one or build your own: dot, cross, A-shaped, any colors. You can restore the default crosshair at any time." } },
            { "choose", new[] { "Нажми на прицел, чтобы установить", "Натисни на приціл, щоб встановити", "Click a crosshair to install it" } },
            { "steps", new[] { "1. Закрой игру   →   2. Выбери прицел   →   3. Запусти игру", "1. Закрий гру   →   2. Вибери приціл   →   3. Запусти гру", "1. Close the game   →   2. Pick a crosshair   →   3. Start the game" } },
            { "badge", new[] { "стоит", "стоїть", "active" } },
            { "standardInfo", new[] { "Обычный прицел, как в игре без модов.", "Звичайний приціл, як у грі без модів.", "The regular crosshair, as in the game without mods." } },
            { "game", new[] { "Игра: ", "Гра: ", "Game: " } },
            { "noGame", new[] { "Папка игры не найдена. Нажми «Папка игры…»", "Теку гри не знайдено. Натисни «Тека гри…»", "Game folder not found. Click \"Game folder…\"" } },
            { "standard", new[] { "Стандартный прицел игры", "Стандартний приціл гри", "Default game crosshair" } },
            { "unknownSet", new[] { "Сейчас в игре: неизвестный набор файлов.", "Зараз у грі: невідомий набір файлів.", "In the game now: an unknown set of files." } },
            { "current", new[] { "Сейчас стоит: ", "Зараз встановлено: ", "Currently installed: " } },
            { "done", new[] { "Готово! Стоит: {0}. Можно запускать игру.", "Готово! Встановлено: {0}. Можна запускати гру.", "Done! Installed: {0}. You can start the game." } },
            { "pick", new[] { "Выбери папку World of Tanks Blitz", "Вибери теку World of Tanks Blitz", "Select the World of Tanks Blitz folder" } },
            { "notGame", new[] { "Это не папка игры. Нужна папка «World of Tanks Blitz», внутри которой есть Data.", "Це не тека гри. Потрібна тека «World of Tanks Blitz», усередині якої є Data.", "This is not the game folder. Choose the \"World of Tanks Blitz\" folder that contains Data." } },
            { "saveFail", new[] { "Не удалось запомнить настройку: ", "Не вдалося запам'ятати налаштування: ", "Could not save the setting: " } },
            { "running", new[] { "Игра сейчас запущена. Закрой её и нажми ещё раз.", "Гра зараз запущена. Закрий її та натисни ще раз.", "The game is running. Close it and click again." } },
            { "updated", new[] {
                "Файлы прицела в игре изменились ({0} шт.). Скорее всего, вышло обновление.\n\nСтарые прицелы могут работать неправильно с новой версией игры.\n\nВсё равно установить? Новые файлы игры сохранятся как «стандартные».",
                "Файли прицілу в грі змінилися ({0} шт.). Найімовірніше, вийшло оновлення.\n\nСтарі приціли можуть працювати неправильно з новою версією гри.\n\nУсе одно встановити? Нові файли гри збережуться як «стандартні».",
                "The crosshair files in the game have changed ({0}). The game was probably updated.\n\nOld crosshairs may not work correctly with the new version.\n\nInstall anyway? The new game files will be saved as the default ones." } },
            { "admin", new[] { "Windows не даёт менять файлы игры. Запусти программу правой кнопкой → «Запуск от имени администратора».", "Windows не дозволяє змінювати файли гри. Запусти програму правою кнопкою → «Запуск від імені адміністратора».", "Windows does not allow changing the game files. Right-click the program → \"Run as administrator\"." } },
            { "failed", new[] { "Не получилось: ", "Не вийшло: ", "Something went wrong: " } },
            { "noOriginals", new[] { "Нет копии оригинальных файлов игры. Перезапусти программу и разреши их скопировать.", "Немає копії оригінальних файлів гри. Перезапусти програму та дозволь їх скопіювати.", "There is no copy of the original game files. Restart the program and let it copy them." } },
            { "firstCopy", new[] {
                "Сейчас программа сохранит копию оригинальных файлов прицела из игры, чтобы их всегда можно было вернуть.\n\nУбедись, что в игре сейчас стандартный прицел (если сомневаешься — проверь целостность файлов в Steam).\n\nСкопировать?",
                "Зараз програма збереже копію оригінальних файлів прицілу з гри, щоб їх завжди можна було повернути.\n\nПереконайся, що в грі зараз стандартний приціл (якщо сумніваєшся — перевір цілісність файлів у Steam).\n\nСкопіювати?",
                "The program will now save a copy of the original crosshair files from the game, so you can always restore them.\n\nMake sure the game currently has the default crosshair (if in doubt, verify the integrity of game files in Steam).\n\nCopy now?" } },
            { "gameFilesMissing", new[] { "В папке игры не найден файл:\n{0}\n\nПроверь целостность файлов в Steam.", "У теці гри не знайдено файл:\n{0}\n\nПеревір цілісність файлів у Steam.", "A file is missing in the game folder:\n{0}\n\nVerify the integrity of game files in Steam." } },
            { "unknownLayout", new[] { "файл игры выглядит не так, как ожидалось. Возможно, там стоит другой мод или вышло обновление.", "файл гри виглядає не так, як очікувалося. Можливо, там стоїть інший мод або вийшло оновлення.", "the game file does not look as expected. Another mod may be installed, or the game was updated." } },
            { "buildFailed", new[] { "Не удалось подготовить готовые прицелы:\n{0}\n\nПроверь целостность файлов в Steam, удали папку Originals рядом с программой и запусти программу снова.", "Не вдалося підготувати готові приціли:\n{0}\n\nПеревір цілісність файлів у Steam, видали теку Originals поруч із програмою та запусти програму знову.", "Could not prepare the built-in crosshairs:\n{0}\n\nVerify the integrity of game files in Steam, delete the Originals folder next to the program and start it again." } },
            { "noPreset", new[] { "Набор не найден: ", "Набір не знайдено: ", "Set not found: " } },
            { "partial", new[] { "Файлы скопировались не полностью. Попробуй ещё раз.", "Файли скопіювалися не повністю. Спробуй ще раз.", "The files were not fully copied. Try again." } },
        };

        // Переводы названий папок в Presets. Папки без перевода показываются как есть.
        static readonly Dictionary<string, string[]> presets = new Dictionary<string, string[]>
        {
            { "1. Зелёная точка", new[] { "1. Зелена крапка", "1. Green dot" } },
            { "2. Красная точка", new[] { "2. Червона крапка", "2. Red dot" } },
            { "3. Сливки и Карамель", new[] { "3. Вершки та Карамель", "3. Cream and Caramel" } },
            { "4. Хлопок и Горячий шоколад", new[] { "4. Бавовна та Гарячий шоколад", "4. Cotton and Hot Chocolate" } },
            { "5. Белая точка, шоколад", new[] { "5. Біла крапка, шоколад", "5. White dot, chocolate" } },
            { "6. Океан", new[] { "6. Океан", "6. Ocean" } },
            { "7. Овсянка и Зола", new[] { "7. Вівсянка та Попіл", "7. Oatmeal and Ash" } },
            { "8. Чёрный, белый, серый", new[] { "8. Чорний, білий, сірий", "8. Black, white, gray" } },
            { "9. А-образный красный", new[] { "9. А-подібний червоний", "9. Red A-shaped" } },
        };


        public static string T(string key) { return texts[key][Lang]; }

        public static string Preset(string folder)
        {
            if (folder == null) return T("standard");
            string[] t;
            return Lang > 0 && presets.TryGetValue(folder, out t) ? t[Lang - 1] : folder;
        }

        public static void Set(string code)
        {
            int i = Array.IndexOf(Codes, code);
            if (i >= 0) Lang = i;
        }
    }

    class Core
    {
        public string Root;
        public string GameDir;

        public Core(string root) { Root = root; }

        public string PresetsDir { get { return Path.Combine(Root, "Presets"); } }
        public string OriginalsDir { get { return Path.Combine(Root, "Originals", "Data"); } }
        string ConfigFile { get { return Path.Combine(Root, "config.txt"); } }

        public static bool IsGameDir(string dir)
        {
            return !string.IsNullOrEmpty(dir) && Directory.Exists(Path.Combine(dir, "Data", "UI", "Screens", "Battle", "Aims"));
        }

        // Принимает и папку игры, и её подпапку Data.
        public static string NormalizeGameDir(string dir)
        {
            if (IsGameDir(dir)) return dir;
            if (!string.IsNullOrEmpty(dir))
            {
                DirectoryInfo parent = Directory.GetParent(dir.TrimEnd('\\'));
                if (parent != null && IsGameDir(parent.FullName)) return parent.FullName;
            }
            return null;
        }

        public string FindGameDir()
        {
            if (File.Exists(ConfigFile))
            {
                string saved = File.ReadAllText(ConfigFile, Encoding.UTF8).Trim();
                if (IsGameDir(saved)) return saved;
            }
            List<string> libs = new List<string>();
            string steam = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) as string;
            if (steam != null)
            {
                steam = steam.Replace('/', '\\');
                libs.Add(steam);
                string vdf = Path.Combine(steam, "steamapps", "libraryfolders.vdf");
                if (File.Exists(vdf))
                    foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\""))
                        libs.Add(m.Groups[1].Value.Replace(@"\\", @"\"));
            }
            libs.Add(@"C:\Program Files (x86)\Steam");
            foreach (string lib in libs)
            {
                string game = Path.Combine(lib, "steamapps", "common", "World of Tanks Blitz");
                if (IsGameDir(game)) return game;
            }
            return null;
        }

        public void SaveGameDir() { File.WriteAllText(ConfigFile, GameDir, Encoding.UTF8); }

        string LangFile { get { return Path.Combine(Root, "lang.txt"); } }

        // Сохранённый язык, а при первом запуске — язык Windows.
        public string LoadLanguage()
        {
            if (File.Exists(LangFile)) return File.ReadAllText(LangFile).Trim();
            string os = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return os == "ru" || os == "uk" ? os : "en";
        }

        public void SaveLanguage(string code) { File.WriteAllText(LangFile, code); }

        public List<string> Presets()
        {
            List<string> list = new List<string>();
            if (Directory.Exists(PresetsDir))
                foreach (string d in Directory.GetDirectories(PresetsDir))
                    if (Directory.Exists(Path.Combine(d, "Data")) || File.Exists(Path.Combine(d, "base.txt"))) list.Add(Path.GetFileName(d));
            list.Sort(StringComparer.CurrentCultureIgnoreCase);
            return list;
        }

        string PresetData(string name) { return Path.Combine(PresetsDir, name, "Data"); }

        // Свой прицел (создан в редакторе) хранит настройки в aim.txt, готовый — в base.txt.
        public bool IsOwn(string name) { return File.Exists(Path.Combine(PresetsDir, name, "aim.txt")); }

        public AimSettings Settings(string name)
        {
            string file = Path.Combine(PresetsDir, name, IsOwn(name) ? "aim.txt" : "base.txt");
            return File.Exists(file) ? AimSettings.Load(file) : null;
        }

        // Файлы игры, которые меняет программа. При первом запуске их копии сохраняются в Originals.
        static readonly string[] GameFiles =
        {
            @"Gfx\Battle\HUD\aim\aim_camera-marker.packed.webp.dvpl",
            @"Gfx\Battle\HUD\aim\aim_camera-marker@2x.packed.webp.dvpl",
            @"Gfx\Battle\HUD\aim\aim_camera-marker_snipe.packed.webp.dvpl",
            @"Gfx\Battle\HUD\aim\aim_camera-marker_snipe@2x.packed.webp.dvpl",
            @"Gfx\Battle\HUD\aim\aim_gun-marker.packed.webp.dvpl",
            @"Gfx\Battle\HUD\aim\aim_gun-marker@2x.packed.webp.dvpl",
            @"Gfx\Battle\HUD\aim\GunSpread.packed.webp.dvpl",
            @"Gfx\Battle\HUD\aim\GunSpread@2x.packed.webp.dvpl",
            @"UI\Screens\Battle\Aims\AimCont.style.yaml.dvpl",
            @"UI\Screens\Battle\Aims\AimDefault.style.yaml.dvpl",
            @"UI\Screens\Battle\Aims\AimDefault.yaml.dvpl",
            @"UI\Screens\Battle\Aims\AimSpread.yaml.dvpl",
            @"UI\Screens\Battle\Styles\ShellStyles.yaml.dvpl",
        };

        public bool NeedOriginals
        {
            get { return !Directory.Exists(OriginalsDir) || Directory.GetFiles(OriginalsDir, "*.dvpl", SearchOption.AllDirectories).Length == 0; }
        }

        public void CopyOriginals()
        {
            foreach (string rel in GameFiles)
                if (!File.Exists(Path.Combine(GameDir, "Data", rel)))
                    throw new Exception(string.Format(L.T("gameFilesMissing"), rel));
            // Сначала во временную папку, чтобы не осталось половины файлов.
            string temp = Path.Combine(Root, "Originals.tmp");
            if (Directory.Exists(temp)) Directory.Delete(temp, true);
            foreach (string rel in GameFiles)
            {
                string dest = Path.Combine(temp, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                File.Copy(Path.Combine(GameDir, "Data", rel), dest);
            }
            if (Directory.Exists(OriginalsDir)) Directory.Delete(OriginalsDir, true); // здесь пусто: проверено NeedOriginals
            Directory.CreateDirectory(Path.GetDirectoryName(OriginalsDir));
            Directory.Move(temp, OriginalsDir);
        }

        // Отпечаток оригиналов: если он изменился (обновление игры), готовые наборы нужно собрать заново.
        string OriginalsStamp()
        {
            StringBuilder b = new StringBuilder();
            foreach (string rel in GameFiles) b.Append(Hash(Path.Combine(OriginalsDir, rel)));
            using (SHA256 sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(b.ToString())));
        }

        // Собирает Data готового набора из base.txt, если её нет или оригиналы обновились.
        public void EnsurePreset(string name)
        {
            string dir = Path.Combine(PresetsDir, name);
            string settings = Path.Combine(dir, "base.txt");
            if (!File.Exists(settings) || IsOwn(name) || NeedOriginals) return;
            string stampFile = Path.Combine(dir, "built.txt");
            string stamp = OriginalsStamp();
            if (Directory.Exists(PresetData(name)))
            {
                // Data без отметки появилась до этой версии программы — оставляем как есть.
                if (!File.Exists(stampFile)) { File.WriteAllText(stampFile, stamp); return; }
                if (File.ReadAllText(stampFile).Trim() == stamp) return;
            }
            string temp = Path.Combine(dir, "build.tmp");
            if (Directory.Exists(temp)) Directory.Delete(temp, true);
            Directory.CreateDirectory(temp);
            try
            {
                Reticle.Build(AimSettings.Load(settings), temp, Root, false);
                if (Directory.Exists(PresetData(name))) Directory.Delete(PresetData(name), true);
                Directory.Move(Path.Combine(temp, "Data"), PresetData(name));
                if (!File.Exists(Path.Combine(dir, "preview.png")))
                    File.Copy(Path.Combine(temp, "preview.png"), Path.Combine(dir, "preview.png"));
                File.WriteAllText(stampFile, stamp);
            }
            finally
            {
                if (Directory.Exists(temp)) Directory.Delete(temp, true);
            }
        }

        public void EnsurePresets()
        {
            foreach (string name in Presets()) EnsurePreset(name);
        }

        // Все файлы, которые программа имеет право менять: ровно то, что лежит в Originals.
        List<string> Managed()
        {
            List<string> list = new List<string>();
            if (Directory.Exists(OriginalsDir))
                foreach (string f in Directory.GetFiles(OriginalsDir, "*.dvpl", SearchOption.AllDirectories))
                    list.Add(f.Substring(OriginalsDir.Length + 1));
            return list;
        }

        static string Hash(string file)
        {
            if (!File.Exists(file)) return "";
            using (SHA256 sha = SHA256.Create())
            using (FileStream s = File.OpenRead(file))
                return Convert.ToBase64String(sha.ComputeHash(s));
        }

        // preset == null означает стандартный прицел игры.
        string SourceFile(string preset, string rel)
        {
            if (preset != null)
            {
                string f = Path.Combine(PresetData(preset), rel);
                if (File.Exists(f)) return f;
            }
            return Path.Combine(OriginalsDir, rel);
        }

        bool Matches(string preset)
        {
            foreach (string rel in Managed())
                if (Hash(Path.Combine(GameDir, "Data", rel)) != Hash(SourceFile(preset, rel))) return false;
            return true;
        }

        // Название установленного набора, "" для стандартного, null если не распознан.
        public string Current()
        {
            if (Managed().Count == 0) return null;
            if (Matches(null)) return "";
            foreach (string p in Presets())
                if (Matches(p)) return p;
            return null;
        }

        // Файлы в игре, не совпадающие ни с оригиналом, ни с одним набором (обычно после обновления игры).
        public List<string> UnknownFiles()
        {
            List<string> unknown = new List<string>();
            List<string> presets = Presets();
            // То, что мы сами поставили в прошлый раз (набор мог быть с тех пор изменён в редакторе).
            HashSet<string> ours = new HashSet<string>(File.Exists(InstalledFile) ? File.ReadAllLines(InstalledFile, Encoding.UTF8) : new string[0]);
            foreach (string rel in Managed())
            {
                string h = Hash(Path.Combine(GameDir, "Data", rel));
                if (h == "" || h == Hash(SourceFile(null, rel)) || ours.Contains(rel + "|" + h)) continue;
                bool known = false;
                foreach (string p in presets)
                    if (h == Hash(SourceFile(p, rel))) { known = true; break; }
                if (!known) unknown.Add(rel);
            }
            return unknown;
        }

        // Новые файлы игры становятся новыми оригиналами; старые оригиналы сохраняются отдельно.
        public void AdoptAsOriginals(List<string> files)
        {
            string old = Path.Combine(Root, "Originals_old", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));
            foreach (string rel in files)
            {
                string keep = Path.Combine(old, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(keep));
                File.Copy(Path.Combine(OriginalsDir, rel), keep, true);
                File.Copy(Path.Combine(GameDir, "Data", rel), Path.Combine(OriginalsDir, rel), true);
            }
        }

        public void Apply(string preset)
        {
            List<string> files = Managed();
            if (files.Count == 0) throw new Exception(L.T("noOriginals"));
            if (preset != null) EnsurePreset(preset);
            if (preset != null && !Directory.Exists(PresetData(preset))) throw new Exception(L.T("noPreset") + preset);
            foreach (string rel in files)
            {
                string dest = Path.Combine(GameDir, "Data", rel);
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                if (File.Exists(dest)) File.SetAttributes(dest, FileAttributes.Normal);
                File.Copy(SourceFile(preset, rel), dest, true);
            }
            if (!Matches(preset)) throw new Exception(L.T("partial"));
            List<string> record = new List<string>();
            foreach (string rel in files) record.Add(rel + "|" + Hash(Path.Combine(GameDir, "Data", rel)));
            File.WriteAllLines(InstalledFile, record.ToArray(), Encoding.UTF8);
        }

        string InstalledFile { get { return Path.Combine(Root, "installed.txt"); } }
    }

    static class Program
    {
        // Служебные ключи для проверки: --game <папка> --apply <набор|standard> ; --shot <файл.png> ;
        // --shot-editor <файл.png> --template <настройки> ; --make <папка> --template <настройки> ;
        // --game <папка> --prepare yes (скопировать оригиналы и собрать готовые наборы без вопросов)
        [STAThread]
        static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Core core = new Core(AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\'));
            string apply = null, shot = null, game = null, lang = null, make = null, template = "", shotEditor = null, source = null;
            bool prepare = false;
            for (int i = 0; i + 1 < args.Length; i += 2)
            {
                if (args[i] == "--source") source = args[i + 1];
                if (args[i] == "--prepare") prepare = true;
                if (args[i] == "--make") make = args[i + 1];
                if (args[i] == "--template") template = args[i + 1];
                if (args[i] == "--shot-editor") shotEditor = args[i + 1];
                if (args[i] == "--apply") apply = args[i + 1];
                if (args[i] == "--shot") shot = args[i + 1];
                if (args[i] == "--game") game = args[i + 1];
                if (args[i] == "--lang") lang = args[i + 1];
            }
            L.Set(lang ?? core.LoadLanguage());
            core.GameDir = game != null ? Core.NormalizeGameDir(game) : core.FindGameDir();

            if (prepare)
            {
                if (game == null || core.GameDir == null) return 2;
                try
                {
                    if (core.NeedOriginals) core.CopyOriginals();
                    core.EnsurePresets();
                    return 0;
                }
                catch (Exception e) { File.WriteAllText(Path.Combine(core.Root, "prepare.error.txt"), e.ToString()); return 1; }
            }

            if (apply != null)
            {
                if (game == null || core.GameDir == null) return 2;
                try
                {
                    core.EnsurePresets();
                    if (core.UnknownFiles().Count > 0) return 3;
                    core.Apply(apply == "standard" ? null : apply);
                    return core.Current() != null ? 0 : 4;
                }
                catch (Exception) { return 1; }
            }

            if (make != null)
            {
                try { Reticle.Build(new AimSettings().With(template), make, core.Root); return 0; }
                catch (Exception e) { File.WriteAllText(make + ".error.txt", e.ToString()); return 1; }
            }

            Form form;
            if (shotEditor != null) { form = new EditorForm(core, source); shot = shotEditor; }
            else form = new MainForm(core);
            if (shot != null)
            {
                form.Show();
                Application.DoEvents();
                using (Bitmap bmp = new Bitmap(form.Width, form.Height))
                {
                    form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
                    bmp.Save(shot, ImageFormat.Png);
                }
                return 0;
            }
            Application.Run(form);
            return 0;
        }
    }
}
