using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Drawing;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class HighDpiTests
    {
        [TestMethod]
        [DataRow(120, 806, 575)]
        [DataRow(144, 968, 690)]
        [DataRow(168, 1129, 805)]
        [DataRow(192, 1290, 920)]
        public void Scale(int dpi, int width, int height)
        {
            Assert.AreEqual(new Size(width, height), HighDpi.Scale(new Size(645, 460), HighDpi.StandardDpi, dpi));
        }

        [TestMethod]
        public void WindowSizeIsStable()
        {
            foreach (int dpi in new[] { 96, 120, 144, 168, 192, 240, 288 })
            {
                for (int size = 300; size < 2000; size++)
                {
                    int scaled = HighDpi.Scale(size, HighDpi.StandardDpi, dpi);
                    Assert.AreEqual(size, HighDpi.Scale(scaled, dpi, HighDpi.StandardDpi), "The window must not grow or shrink after each start.");
                }
            }
        }
    }
}
