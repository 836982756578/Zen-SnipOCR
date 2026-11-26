// Zen Snip & OCR - Ekran Alıntısı, Resimden Yazı Kopyalama & Renk Damlalığı
// Geliştirici: Serkan ŞENTÜRK
// Telif Hakkı © 2026 Serkan ŞENTÜRK. Tüm Hakları Saklıdır.

using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Windows.Media;

namespace ZenSnip
{
    public class App : System.Windows.Application
    {
        private static Mutex _mutex;
        private NotifyIcon _trayIcon;
        private HwndSource _msgWindow;
        private HudNotification _hud;
        private ToolStripMenuItem _authorItem;
        private ToolStripMenuItem _snipItem;
        private ToolStripMenuItem _colorItem;
        private ToolStripMenuItem _langItem;
        private ToolStripMenuItem _devProfileItem;
        private ToolStripMenuItem _projectRepoItem;
        private ToolStripMenuItem _aboutItem;
        private ToolStripMenuItem _exitItem;

        private const int HK_SNIP = 7001;
        private const int HK_COLOR = 7002;

        [STAThread]
        public static void Main()
        {
            bool createdNew;
            _mutex = new Mutex(true, "ZenSnip_SingleInstance_Mutex_SerkanSenturk_2026", out createdNew);

            if (!createdNew)
            {
                System.Windows.MessageBox.Show(
                    Lang.T(
                        "Zen Snip & OCR is already running in the background!\n\n• Extract text from screen: Ctrl + Shift + S\n• Pick pixel color code: Ctrl + Shift + C\n\nDeveloper: Serkan ŞENTÜRK",
                        "Zen Snip & OCR zaten arka planda çalışıyor!\n\n• Ekrandan yazı kopyalamak için: Ctrl + Shift + S\n• Renk kodu seçmek için: Ctrl + Shift + C\n\nGeliştirici: Serkan ŞENTÜRK"),
                    "Zen Snip & OCR",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            App app = new App();
            app.Run();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            _hud = new HudNotification();

            CreateMessageWindow();
            SetupTrayIcon();

            // Periodic memory trimming
            System.Windows.Threading.DispatcherTimer trimTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(30)
            };
            trimTimer.Tick += (s, ev) =>
            {
                try
                {
                    NativeMethods.SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, -1, -1);
                }
                catch { }
            };
            trimTimer.Start();
        }

        private void CreateMessageWindow()
        {
            HwndSourceParameters p = new HwndSourceParameters("ZenSnipMessageWindow")
            {
                WindowStyle = 0,
                Width = 0,
                Height = 0
            };
            _msgWindow = new HwndSource(p);
            _msgWindow.AddHook(WndProc);

            IntPtr handle = _msgWindow.Handle;

            // Ctrl + Shift + S (VK_S = 0x53)
            NativeMethods.RegisterHotKey(handle, HK_SNIP, NativeMethods.MOD_CONTROL | NativeMethods.MOD_SHIFT | NativeMethods.MOD_NOREPEAT, 0x53);

            // Ctrl + Shift + C (VK_C = 0x43)
            NativeMethods.RegisterHotKey(handle, HK_COLOR, NativeMethods.MOD_CONTROL | NativeMethods.MOD_SHIFT | NativeMethods.MOD_NOREPEAT, 0x43);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == NativeMethods.WM_HOTKEY)
            {
                int id = wParam.ToInt32();
                if (id == HK_SNIP)
                {
                    StartSnip(false);
                    handled = true;
                }
                else if (id == HK_COLOR)
                {
                    StartSnip(true);
                    handled = true;
                }
            }
            return IntPtr.Zero;
        }

        public void StartSnip(bool isColorPicker)
        {
            SnipOverlay overlay = new SnipOverlay(isColorPicker, (msg, accent) =>
            {
                _hud.ShowHud(msg, accent);
            });
            overlay.Show();
            overlay.Activate();
        }

        private void SetupTrayIcon()
        {
            _trayIcon = new NotifyIcon();
            _trayIcon.Text = "Zen Snip & OCR | Serkan ŞENTÜRK";
            _trayIcon.Icon = LoadAppIcon();
            _trayIcon.Visible = true;

            _trayIcon.DoubleClick += (s, e) => StartSnip(false);

            ContextMenuStrip menu = new ContextMenuStrip();

            ToolStripMenuItem titleItem = new ToolStripMenuItem("☯️ Zen Snip & OCR");
            titleItem.Font = new System.Drawing.Font(titleItem.Font, System.Drawing.FontStyle.Bold);
            titleItem.Enabled = false;
            menu.Items.Add(titleItem);

            _authorItem = new ToolStripMenuItem();
            _authorItem.Font = new System.Drawing.Font(_authorItem.Font.FontFamily, 8.5f, System.Drawing.FontStyle.Italic);
            _authorItem.Enabled = false;
            menu.Items.Add(_authorItem);

            menu.Items.Add(new ToolStripSeparator());

            _snipItem = new ToolStripMenuItem();
            _snipItem.Click += (s, e) => StartSnip(false);
            menu.Items.Add(_snipItem);

            _colorItem = new ToolStripMenuItem();
            _colorItem.Click += (s, e) => StartSnip(true);
            menu.Items.Add(_colorItem);

            menu.Items.Add(new ToolStripSeparator());

            _langItem = new ToolStripMenuItem();
            _langItem.Click += (s, e) =>
            {
                Lang.Toggle();
                UpdateTrayLanguage();
                if (_hud != null)
                {
                    _hud.ShowHud(
                        Lang.T("🌐 Language switched to English (EN)", "🌐 Dil Türkçe olarak değiştirildi (TR)"),
                        System.Windows.Media.Color.FromRgb(0, 230, 190));
                }
            };
            menu.Items.Add(_langItem);

            menu.Items.Add(new ToolStripSeparator());

            _devProfileItem = new ToolStripMenuItem();
            _devProfileItem.Click += (s, e) =>
            {
                try { Process.Start(new ProcessStartInfo("https://github.com/836982756578") { UseShellExecute = true }); } catch { }
            };
            menu.Items.Add(_devProfileItem);

            _projectRepoItem = new ToolStripMenuItem();
            _projectRepoItem.Click += (s, e) =>
            {
                try { Process.Start(new ProcessStartInfo("https://github.com/836982756578/Zen-SnipOCR") { UseShellExecute = true }); } catch { }
            };
            menu.Items.Add(_projectRepoItem);

            _aboutItem = new ToolStripMenuItem();
            _aboutItem.Click += (s, e) =>
            {
                System.Windows.MessageBox.Show(
                    Lang.T(
                        "Zen Snip & OCR v1.0.0\n\n" +
                        "🌟 Developer: Serkan ŞENTÜRK\n" +
                        "Copyright: © 2026 Serkan ŞENTÜRK. All Rights Reserved.\n\n" +
                        "Draw a rectangle over any uncopyable text in images, videos, or PDFs\n" +
                        "to extract text to your clipboard (offline OCR), or pick any pixel's\n" +
                        "HEX/RGB color code in one click.\n\n" +
                        "• 100% Local & Offline Windows OCR Engine\n" +
                        "• Ctrl + Shift + S: Screen Snip & OCR Text Copy\n" +
                        "• Ctrl + Shift + C: Pixel Color Picker (HEX/RGB)\n" +
                        "• Built-in English & Turkish (EN / TR) Interface\n" +
                        "• Ultra Lightweight (~2 MB RAM) & Portable\n\n" +
                        "GitHub: https://github.com/836982756578/Zen-SnipOCR",
                        "Zen Snip & OCR v1.0.0\n\n" +
                        "🌟 Geliştirici: Serkan ŞENTÜRK\n" +
                        "Telif Hakkı: © 2026 Serkan ŞENTÜRK. Tüm Hakları Saklıdır.\n\n" +
                        "Ekrandan kopyalanamayan resim, video ve PDF yazılarının üzerine\n" +
                        "dikdörtgen çizerek metin olarak kopyalamanızı (OCR) ve piksel renk\n" +
                        "kodlarını (HEX/RGB) tek tıkla almanızı sağlar.\n\n" +
                        "• %100 Yerel ve Çevrimdışı Windows OCR Desteği\n" +
                        "• Ctrl + Shift + S: Ekrandan Yazı ve Resim Kopyala\n" +
                        "• Ctrl + Shift + C: Renk Damlalığı (HEX/RGB)\n" +
                        "• Dahili İngilizce ve Türkçe (EN / TR) Arayüz\n" +
                        "• Ultra Düşük Bellek (~2 MB RAM) ve Taşınabilir\n\n" +
                        "GitHub: https://github.com/836982756578/Zen-SnipOCR"),
                    Lang.T("About Zen Snip & OCR", "Zen Snip Hakkında"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            };
            menu.Items.Add(_aboutItem);

            menu.Items.Add(new ToolStripSeparator());

            _exitItem = new ToolStripMenuItem();
            _exitItem.Click += (s, e) => ExitApplication();
            menu.Items.Add(_exitItem);

            UpdateTrayLanguage();
            _trayIcon.ContextMenuStrip = menu;
        }

        private void UpdateTrayLanguage()
        {
            if (_authorItem != null)
                _authorItem.Text = Lang.T("👤 Developer: Serkan ŞENTÜRK", "👤 Geliştirici: Serkan ŞENTÜRK");
            if (_snipItem != null)
                _snipItem.Text = Lang.T("✂️ Screen Snip & Copy Text (Ctrl+Shift+S)", "✂️ Ekran Alıntısı & Yazı Kopyala (Ctrl+Shift+S)");
            if (_colorItem != null)
                _colorItem.Text = Lang.T("🎨 Color Picker / Eyedropper (Ctrl+Shift+C)", "🎨 Renk Damlalığı / Picker (Ctrl+Shift+C)");
            if (_langItem != null)
                _langItem.Text = Lang.T("🌐 Language: EN / TR (Switch to Türkçe)", "🌐 Dil: TR / EN (Switch to English)");
            if (_devProfileItem != null)
                _devProfileItem.Text = Lang.T("🌐 Developer Profile (GitHub)", "🌐 Geliştirici Sayfası (GitHub)");
            if (_projectRepoItem != null)
                _projectRepoItem.Text = Lang.T("⭐ Zen Snip GitHub Repository", "⭐ Zen Snip GitHub");
            if (_aboutItem != null)
                _aboutItem.Text = Lang.T("ℹ️ About Zen Snip & OCR", "ℹ️ Zen Snip Hakkında");
            if (_exitItem != null)
                _exitItem.Text = Lang.T("🚪 Exit", "🚪 Çıkış");
        }

        private System.Drawing.Icon LoadAppIcon()
        {
            try
            {
                string icoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app.ico");
                if (File.Exists(icoPath))
                {
                    return new System.Drawing.Icon(icoPath, SystemInformation.SmallIconSize);
                }
                return System.Drawing.Icon.ExtractAssociatedIcon(Process.GetCurrentProcess().MainModule.FileName);
            }
            catch
            {
                return SystemIcons.Application;
            }
        }

        private void ExitApplication()
        {
            if (_msgWindow != null)
            {
                NativeMethods.UnregisterHotKey(_msgWindow.Handle, HK_SNIP);
                NativeMethods.UnregisterHotKey(_msgWindow.Handle, HK_COLOR);
                _msgWindow.Dispose();
                _msgWindow = null;
            }

            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }

            if (_mutex != null)
            {
                _mutex.ReleaseMutex();
                _mutex.Dispose();
            }

            Shutdown();
        }
    }
}
