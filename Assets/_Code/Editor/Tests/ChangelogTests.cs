using System;
using FattestInc.Windows;
using NUnit.Framework;

namespace FattestInc.Tests {
    public class ChangelogTests {
        [Test]
        public void ParseItems_KeepsBulletLinesWithoutPrefix() {
            const string body = "<align=\"center\"><b>Version 0.1.4</b></align>\r\n<align=\"center\">2025.05.06</align>\r\n\r\n• Public release\r\n•Basic mechanics \r\nnot a bullet\r\n• ";
            CollectionAssert.AreEqual(new[] { "Public release", "Basic mechanics" }, ChangelogWindow.ParseItems(body));
        }

        [Test]
        public void ParseItems_EmptyBody() {
            Assert.IsEmpty(ChangelogWindow.ParseItems(""));
            Assert.IsEmpty(ChangelogWindow.ParseItems(null));
        }

        [Test]
        public void FormatDate_DayShortMonthYear() {
            Assert.AreEqual("29 Oct 2026", ChangelogWindow.FormatDate(new DateTime(2026, 10, 29)));
            Assert.AreEqual("6 May 2025", ChangelogWindow.FormatDate(new DateTime(2025, 5, 6)));
        }

        [Test]
        public void LoadAll_ParsesShippedFiles() {
            var docs = ChangelogWindow.LoadAll();
            Assert.IsNotEmpty(docs);
            foreach (var doc in docs) {
                Assert.IsNotEmpty(doc.Items, doc.Version.ToString());
                foreach (var item in doc.Items)
                    StringAssert.DoesNotStartWith("<", item);
            }
        }
    }
}
