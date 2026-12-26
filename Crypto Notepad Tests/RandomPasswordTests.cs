using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class RandomPasswordTests
    {
        private static PasswordRules GetRules(int length)
        {
            return new PasswordRules { Length = length, Uppercase = true, Lowercase = true, Digits = true, Special = true };
        }

        [TestMethod]
        [DataRow(4, 1, 1)]
        [DataRow(12, 3, 2)]
        [DataRow(12, 5, 5)]
        [DataRow(256, 20, 20)]
        public void PasswordHasAllSelectedCharacters(int length, int minDigits, int minSpecial)
        {
            PasswordRules rules = GetRules(length);
            rules.MinDigits = minDigits;
            rules.MinSpecial = minSpecial;
            for (int i = 0; i < 500; i++)
            {
                string password = rules.Generate();
                Assert.AreEqual(length, password.Length);
                Assert.IsTrue(password.Any(c => c >= 'A' && c <= 'Z') && password.Any(c => c >= 'a' && c <= 'z'), password);
                Assert.IsTrue(password.Count(char.IsDigit) >= minDigits, password);
                Assert.IsTrue(password.Count(PasswordRules.SpecialCharacters.Contains) >= minSpecial, password);
                Assert.IsTrue(password.All(c => c > ' ' && c < 127), password);
            }
        }

        [TestMethod]
        public void OnlySelectedCharactersAreUsed()
        {
            PasswordRules rules = new PasswordRules { Length = 200, Digits = true };
            Assert.IsTrue(rules.Generate().All(char.IsDigit));
            rules.AvoidAmbiguous = true;
            CollectionAssert.AreEquivalent("23456789".ToList(), string.Concat(Enumerable.Range(0, 20).Select(i => rules.Generate())).Distinct().ToList());
            rules = GetRules(200);
            rules.AvoidAmbiguous = true;
            string passwords = string.Concat(Enumerable.Range(0, 100).Select(i => rules.Generate()));
            Assert.IsFalse(passwords.Any("Il1|O0o".Contains));
            Assert.AreEqual(24 + 24 + 8 + 8, passwords.Distinct().Count());
        }

        [TestMethod]
        public void WrongRulesAreRejected()
        {
            Assert.IsNotNull(new PasswordRules { Length = 10 }.Error);
            PasswordRules rules = GetRules(6);
            rules.MinDigits = 3;
            Assert.IsNull(rules.Error);
            rules.MinSpecial = 2;
            Assert.IsNotNull(rules.Error);
            rules.Special = false;
            Assert.IsNull(rules.Error);
        }

        [TestMethod]
        public void RequiredCharactersAreNotAlwaysInTheSamePlace()
        {
            PasswordRules rules = GetRules(8);
            for (int place = 0; place < 8; place++)
            {
                Assert.IsTrue(Enumerable.Range(0, 500).Select(i => rules.Generate()).Any(password => char.IsDigit(password[place])));
            }
        }

        [TestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(10)]
        [DataRow(7776)]
        public void NumbersHaveTheSameProbability(int count)
        {
            int[] numbers = new int[count];
            for (int i = 0; i < count * 100; i++)
            {
                numbers[SecureRandom.Next(count)]++;
            }
            Assert.IsTrue(numbers.Min() > 40 && numbers.Max() < 180, numbers.Min() + "-" + numbers.Max());
        }

        [TestMethod]
        public void StrengthIsRight()
        {
            Assert.AreEqual(10 * Math.Log(10, 2), new PasswordRules { Length = 10, Digits = true }.Strength, 0.001);
            Assert.AreEqual(6 * Math.Log(7776, 2), new PassphraseRules { WordCount = 6 }.Strength, 0.001);
            Assert.IsTrue(GetRules(20).Strength < 20 * Math.Log(70, 2));
        }

        [TestMethod]
        public void PassphraseFollowsTheRules()
        {
            PassphraseRules rules = new PassphraseRules { WordCount = 5, Separator = " " };
            Assert.IsTrue(Enumerable.Range(0, 200).Select(i => rules.Generate()).All(phrase => phrase.Split(' ').Length == 5 && phrase.All(c => c >= 'a' && c <= 'z' || c == ' ' || c == '-')));
            rules.CapitalLetters = true;
            rules.AddDigit = true;
            Assert.IsTrue(Enumerable.Range(0, 200).Select(i => rules.Generate()).All(phrase => phrase.Split(' ').All(word => char.IsUpper(word[0])) && phrase.Count(char.IsDigit) == 1));
            Assert.AreEqual(100, Enumerable.Range(0, 100).Select(i => rules.Generate()).Distinct().Count());
        }
    }
}
