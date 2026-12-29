using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace RedlineControl
{
    public static class Program
    {
        private const string MutexName = "Local\\RedlineControlSingleInstance";
        private const string ShowEventName = "Local\\RedlineControlShow";

        [STAThread]
        public static int Main(string[] args)
        {
            if (args != null && args.Length > 0 && args[0] == "--snapshot")
            {
                string dir = args.Length > 1 ? args[1] : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preview");
                bool compact = false;
                bool publicPreview = false;
                for (int i = 2; i < args.Length; i++)
                {
                    if (args[i] == "--compact" || args[i] == "--small") compact = true;
                    if (args[i] == "--public" || args[i] == "--sanitize") publicPreview = true;
                    if (args[i] == "--overview-style" && i + 1 < args.Length)
                    {
                        string style = args[i + 1];
                        MainWindow.PreviewOverviewStyle = (style == "minimal" || style == "dense" || style == "hero") ? style : "compact";
                        i++;
                    }
                }
                return PreviewRunner.Run(dir, compact, publicPreview);
            }
            if (args != null && args.Length > 0 && args[0] == "--selftest")
            {
                return SelfTestRunner.Run(args.Length > 1 ? args[1] : null);
            }
            bool createdNew = false;
            using (Mutex mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    try
                    {
                        using (EventWaitHandle show = EventWaitHandle.OpenExisting(ShowEventName))
                        {
                            show.Set();
                        }
                    }
                    catch { }
                    return 0;
                }
                try
                {
                    Application app = new Application();
                    app.ShutdownMode = ShutdownMode.OnMainWindowClose;
                    app.DispatcherUnhandledException += OnDispatcherException;
                    AppDomain.CurrentDomain.UnhandledException += OnDomainException;
                    MainWindow window = new MainWindow();
                    app.Run(window);
                    return 0;
                }
                catch (Exception ex)
                {
                    LogError("FATAL", ex);
                    try { MessageBox.Show("REDLINE Control не смог запуститься:\n\n" + ex.GetBaseException().Message, "REDLINE Control", MessageBoxButton.OK, MessageBoxImage.Error); } catch { }
                    return 1;
                }
            }
        }

        private static void OnDispatcherException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            LogError("UI", e.Exception);
            e.Handled = true;
            try { MessageBox.Show("Произошла ошибка интерфейса:\n\n" + e.Exception.GetBaseException().Message + "\n\nПодробности записаны в error.log.", "REDLINE Control", MessageBoxButton.OK, MessageBoxImage.Warning); } catch { }
        }

        private static void OnDomainException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            LogError("DOMAIN", ex ?? new Exception("Unknown fatal error"));
        }

        public static void LogError(string source, Exception ex)
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RedlineControl");
                Directory.CreateDirectory(dir);
                string path = Path.Combine(dir, "error.log");
                string text = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] [" + source + "] " + ex.ToString() + "\r\n\r\n";
                File.AppendAllText(path, text, Encoding.UTF8);
            }
            catch { }
        }
    }
}
