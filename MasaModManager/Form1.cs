// this is the first application ive made with winform, dont judge me
// also, chat gpt helped a lot with the path saving and prompting, sorry

using System.Diagnostics;
using System.Text.Json;

namespace MasaModManager
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        public class Mod
        {
            public string title { get; set; }
            public string download { get; set; }
            public bool enabled { get; set; }
        }

        private string GamePath = "";
        private string SettingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MasaModManager", "settings.txt");
        private string ProductionURL = "https://raw.githubusercontent.com/Instel12/MasaModManager/refs/heads/master/Mods.json"; // i think lol

        private List<Mod> mods;

        private void SavePath()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            File.WriteAllText(SettingsPath, GamePath);
        }

        private void LoadPath()
        {
            if (File.Exists(SettingsPath))
            {
                GamePath = File.ReadAllText(SettingsPath);
            }
        }

        private async void Main_Load(object sender, EventArgs e)
        {
            LoadPath();

            if (string.IsNullOrEmpty(GamePath) || !File.Exists(Path.Combine(GamePath, "Gorilla Tag.exe")))
            {
                if (!SelectPath())
                {
                    Close();
                    return;
                }
            }

            checkedListBox1.Items.Add("BepInEx", true);

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string json = await client.GetStringAsync(ProductionURL);

                    mods = JsonSerializer.Deserialize<List<Mod>>(json);

                    foreach (Mod mod in mods)
                    {
                        checkedListBox1.Items.Add(mod.title, mod.enabled);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to fetch mod list!\n\n" + ex.Message, "Masa Mod Manager");
            }
        }

        private bool SelectPath()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select Gorilla Tag.exe";
                dialog.Filter = "Gorilla Tag executable (Gorilla Tag.exe)|Gorilla Tag.exe";
                dialog.FileName = "Gorilla Tag.exe";

                dialog.InitialDirectory = "C:\\Program Files (x86)\\Steam\\steamapps\\common\\Gorilla Tag";

                if (dialog.ShowDialog() != DialogResult.OK) return false;

                if (Path.GetFileName(dialog.FileName) != "Gorilla Tag.exe")
                {
                    MessageBox.Show("Please select Gorilla Tag.exe!");
                    return false;
                }

                GamePath = Path.GetDirectoryName(dialog.FileName)!;

                SavePath();

                return true;
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await DownloadBepInEx();
            DeleteMods();
            await InstallMods();
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.Index == 0)
            {
                e.NewValue = CheckState.Checked;
            }
        }

        private async Task DownloadBepInEx()
        {
            string url = "https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_win_x64_5.4.23.6.zip";
            string zipPath = Path.Combine(Path.GetTempPath(), "BepInEx.zip");

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    byte[] data = await client.GetByteArrayAsync(url);
                    await File.WriteAllBytesAsync(zipPath, data);
                }

                System.IO.Compression.ZipFile.ExtractToDirectory(zipPath, GamePath, true);

                string pluginsPath = Path.Combine(GamePath, "BepInEx", "plugins");
                Directory.CreateDirectory(pluginsPath);

                File.Delete(zipPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("BepInEx installation failed.\n" + ex.Message);
            }
        }

        private async Task InstallMods()
        {
            string pluginsPath = Path.Combine(GamePath, "BepInEx", "plugins");

            Directory.CreateDirectory(pluginsPath);

            using (HttpClient client = new HttpClient())
            {
                foreach (object item in checkedListBox1.CheckedItems)
                {
                    string modName = item.ToString();

                    if (modName != "BepInEx")
                    {
                        Mod mod = mods.Find(m => m.title == modName);

                        try
                        {
                            byte[] data = await client.GetByteArrayAsync(mod.download);
                            string filePath = Path.Combine(pluginsPath, Path.GetFileName(new Uri(mod.download).LocalPath));

                            await File.WriteAllBytesAsync(filePath, data);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Failed to install {mod.title}.\n{ex.Message}", "Masa Mod Manager");
                        }
                    }
                }
            }

            MessageBox.Show("Done installing mods!", "Masa Mod Manager");
        }

        private void DeleteMods()
        {
            string pluginsPath = Path.Combine(GamePath, "BepInEx", "plugins");

            foreach (Mod mod in mods)
            {
                bool enabled = checkedListBox1.CheckedItems.Cast<string>().Contains(mod.title);

                string fileName = Path.GetFileName(new Uri(mod.download).LocalPath);
                string filePath = Path.Combine(pluginsPath, fileName);

                if (!enabled)
                {
                    File.Delete(filePath);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = "https://discord.gg/6gxhK3bxFq", UseShellExecute = true });
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Process.Start("explorer.exe", GamePath);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Process.Start("explorer.exe", Path.Combine(GamePath, "bepinex", "plugins"));
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = "https://github.com/Instel12/MasaModManager", UseShellExecute = true });
        }
    }
}
