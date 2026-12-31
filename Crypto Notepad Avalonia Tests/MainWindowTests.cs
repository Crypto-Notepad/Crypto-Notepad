using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Crypto_Notepad.Tests
{
    /// <summary>
    /// The windows work without a screen here, so the tests run in every system and in GitHub Actions
    /// </summary>
    [TestClass]
    public class MainWindowTests
    {
        const string password = "test Пароль 1";
        private static HeadlessUnitTestSession session;

        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).WithInterFont();
        }

        [ClassInitialize]
        public static void Start(TestContext context)
        {
            session = HeadlessUnitTestSession.StartNew(typeof(MainWindowTests));
        }

        [ClassCleanup]
        public static void Stop()
        {
            session.Dispose();
        }

        private static Task Run(Func<Task> test)
        {
            return session.Dispatch(async () => { await test(); return true; }, CancellationToken.None);
        }

        private static async Task<PasswordWindow> WaitForPasswordWindow(Window owner, Window previous = null)
        {
            Stopwatch time = Stopwatch.StartNew();
            while (time.Elapsed.TotalSeconds < 20)
            {
                PasswordWindow window = owner.OwnedWindows.OfType<PasswordWindow>().FirstOrDefault(item => item != previous);
                if (window != null)
                {
                    return window;
                }
                await Task.Delay(20);
            }
            throw new TimeoutException("There is no password window.");
        }

        private static void Enter(PasswordWindow window, string text)
        {
            window.KeyTextInput(text);
            window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        }

        // The pictures are made only if a folder is given
        private static void Capture(Window window, string name)
        {
            string folder = Environment.GetEnvironmentVariable("PICTURES");
            if (folder == null)
            {
                return;
            }
            foreach (ThemeVariant theme in new[] { ThemeVariant.Light, ThemeVariant.Dark })
            {
                Application.Current.RequestedThemeVariant = theme;
                Dispatcher.UIThread.RunJobs();
                window.CaptureRenderedFrame().Save(Path.Combine(folder, name + "-" + theme + ".png"), new PngBitmapEncoderOptions());
            }
        }

        [TestMethod]
        public Task SaveAndOpen()
        {
            return Run(async () =>
            {
                using (TempFolder folder = new TempFolder())
                {
                    string path = folder.GetPath("нотатка.cnp");
                    MainWindow window = new MainWindow();
                    window.Show();
                    window.Editor.TextArea.Focus();
                    window.KeyTextInput("Привіт, світе");
                    window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
                    window.KeyTextInput("second line 😀");
                    Assert.IsTrue(window.Editor.IsModified);
                    await window.SaveTo(path, new PasswordInMemory(password), null);
                    Assert.IsFalse(window.Editor.IsModified);
                    window.Close();
                    Assert.AreEqual("Привіт, світе\nsecond line 😀", await AES.Decrypt(File.ReadAllText(path), password));

                    window = new MainWindow();
                    window.Show();
                    Task opening = window.OpenFile(path);
                    PasswordWindow first = await WaitForPasswordWindow(window);
                    Capture(first, "password");
                    Enter(first, "wrong");
                    PasswordWindow second = await WaitForPasswordWindow(window, first);
                    Capture(second, "wrong-password");
                    Assert.AreEqual("Wrong password", second.ErrorText.Text);
                    Enter(second, password);
                    await opening;
                    Assert.AreEqual("Привіт, світе\nsecond line 😀", window.Editor.Text);
                    Assert.IsFalse(window.Editor.IsModified);
                    StringAssert.StartsWith(window.Title, "нотатка.cnp");
                    Capture(window, "main");

                    // Without a click in the text
                    window.KeyTextInput("new ");
                    Assert.AreEqual("new Привіт, світе\nsecond line 😀", window.Editor.Text);
                    if (!OperatingSystem.IsMacOS()) // the keys are handled by its menu, which isn't available here
                    {
                        window.KeyPressQwerty(PhysicalKey.S, RawInputModifiers.Control);
                        for (int i = 0; i < 500 && window.Editor.IsModified; i++)
                        {
                            await Task.Delay(20);
                        }
                        Assert.AreEqual(window.Editor.Text, await AES.Decrypt(File.ReadAllText(path), password));
                    }
                    window.Editor.IsModified = false;
                    window.Close();
                }
            });
        }

        [TestMethod]
        public Task BigText()
        {
            return Run(() =>
            {
                MainWindow window = new MainWindow();
                window.Show();
                StringBuilder text = new StringBuilder();
                for (int i = 0; i < 100000; i++)
                {
                    text.Append("line ").Append(i).Append(" with some words in it\n");
                }
                Stopwatch time = Stopwatch.StartNew();
                window.Editor.Text = text.ToString();
                Dispatcher.UIThread.RunJobs();
                window.CaptureRenderedFrame();
                long opening = time.ElapsedMilliseconds;
                window.Editor.TextArea.Focus();
                time.Restart();
                for (int i = 0; i < 100; i++)
                {
                    window.KeyTextInput("a");
                    Dispatcher.UIThread.RunJobs();
                    window.CaptureRenderedFrame();
                }
                double key = time.Elapsed.TotalMilliseconds / 100;
                Console.WriteLine("100,000 lines: shown in " + opening + " ms, " + key.ToString("0.0") + " ms for a key");
                window.Editor.IsModified = false;
                window.Close();
                Assert.IsLessThan(5000, opening);
                Assert.IsLessThan(50, key);
                return Task.CompletedTask;
            });
        }
    }
}
