using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace Crypto_Notepad
{
    interface IPasswordRules
    {
        /// <summary>
        /// Why a password can't be generated, null if everything is fine
        /// </summary>
        string Error { get; }

        /// <summary>
        /// How many bits of randomness a password has, if the attacker knows the rules
        /// </summary>
        double Strength { get; }

        string Generate();
    }

    sealed class PasswordRules : IPasswordRules
    {
        public const string SpecialCharacters = "!@#$%^&*";
        const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string lowercase = "abcdefghijklmnopqrstuvwxyz";
        const string digits = "0123456789";
        const string ambiguous = "Il1|O0o";

        public int Length { get; set; }
        public bool Uppercase { get; set; }
        public bool Lowercase { get; set; }
        public bool Digits { get; set; }
        public bool Special { get; set; }
        public int MinDigits { get; set; } = 1;
        public int MinSpecial { get; set; } = 1;
        public bool AvoidAmbiguous { get; set; }

        public string Error
        {
            get
            {
                List<KeyValuePair<string, int>> types = GetTypes();
                return types.Count == 0 ? "Select at least one type of characters" : types.Sum(type => type.Value) > Length ? "The length is too short" : null;
            }
        }

        public double Strength
        {
            get
            {
                List<KeyValuePair<string, int>> types = GetTypes();
                int all = types.Sum(type => type.Key.Length);
                // The positions of the required characters are not counted, so the real strength is a little higher
                return types.Sum(type => type.Value * Math.Log(type.Key.Length, 2)) + (Length - types.Sum(type => type.Value)) * Math.Log(all, 2);
            }
        }

        public string Generate()
        {
            List<KeyValuePair<string, int>> types = GetTypes();
            string all = string.Concat(types.Select(type => type.Key));
            List<char> password = new List<char>();
            foreach (KeyValuePair<string, int> type in types)
            {
                for (int i = 0; i < type.Value; i++)
                {
                    password.Add(type.Key[SecureRandom.Next(type.Key.Length)]);
                }
            }
            while (password.Count < Length)
            {
                password.Add(all[SecureRandom.Next(all.Length)]);
            }
            for (int i = password.Count - 1; i > 0; i--)
            {
                int j = SecureRandom.Next(i + 1);
                char character = password[i];
                password[i] = password[j];
                password[j] = character;
            }
            return new string(password.ToArray());
        }

        /// <summary>
        /// The characters of every selected type, and how many of them a password must have
        /// </summary>
        private List<KeyValuePair<string, int>> GetTypes()
        {
            List<KeyValuePair<string, int>> types = new List<KeyValuePair<string, int>>();
            void Add(bool selected, string characters, int minimum)
            {
                if (selected)
                {
                    types.Add(new KeyValuePair<string, int>(AvoidAmbiguous ? string.Concat(characters.Where(c => !ambiguous.Contains(c))) : characters, minimum));
                }
            }
            Add(Uppercase, uppercase, 1);
            Add(Lowercase, lowercase, 1);
            Add(Digits, digits, MinDigits);
            Add(Special, SpecialCharacters, MinSpecial);
            return types;
        }
    }

    sealed class PassphraseRules : IPasswordRules
    {
        internal static readonly Lazy<string[]> words = new Lazy<string[]>(LoadWords);

        public int WordCount { get; set; }
        public string Separator { get; set; } = "";
        public bool CapitalLetters { get; set; }
        public bool AddDigit { get; set; }

        public string Error => null;

        public double Strength => WordCount * Math.Log(words.Value.Length, 2) + (AddDigit ? Math.Log(10 * WordCount, 2) : 0);

        public string Generate()
        {
            string[] phrase = new string[WordCount];
            for (int i = 0; i < WordCount; i++)
            {
                string word = words.Value[SecureRandom.Next(words.Value.Length)];
                phrase[i] = CapitalLetters ? char.ToUpperInvariant(word[0]) + word.Substring(1) : word;
            }
            if (AddDigit)
            {
                phrase[SecureRandom.Next(WordCount)] += SecureRandom.Next(10);
            }
            return string.Join(Separator, phrase);
        }

        // https://www.eff.org/dice
        private static string[] LoadWords()
        {
            using (StreamReader reader = new StreamReader(typeof(PassphraseRules).Assembly.GetManifestResourceStream("words.txt")))
            {
                return reader.ReadToEnd().Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            }
        }
    }

    static class SecureRandom
    {
        private static readonly RandomNumberGenerator generator = RandomNumberGenerator.Create();

        /// <summary>
        /// All numbers from 0 to count - 1 have the same probability
        /// </summary>
        public static int Next(int count)
        {
            byte[] bytes = new byte[sizeof(uint)];
            uint limit = uint.MaxValue - uint.MaxValue % (uint)count;
            uint number;
            do
            {
                generator.GetBytes(bytes);
                number = BitConverter.ToUInt32(bytes, 0);
            }
            while (number >= limit);
            return (int)(number % (uint)count);
        }
    }

    /// <summary>
    /// A rough estimate: words, repeats and sequences are much easier to guess than random characters
    /// </summary>
    static class PasswordStrength
    {
        private const int maxLength = 128; // a longer password is strong anyway or repeats itself
        private const int minWordLength = 3;
        private const double commonBits = 7;
        private const double patternBits = 3;

        private static readonly string[] common =
        {
            "password", "passwort", "passw", "admin", "administrator", "welcome", "letmein", "login", "master", "monkey", "dragon", "iloveyou", "sunshine",
            "princess", "football", "baseball", "superman", "batman", "shadow", "michael", "trustno", "hello", "secret", "changeme", "default", "guest",
            "user", "test", "root", "qwerty", "qwertz", "azerty", "crypto", "notepad", "love"
        };
        private static readonly string[] keyboard = { "qwertyuiop", "asdfghjkl", "zxcvbnm", "1234567890", "1qaz2wsx3edc4rfv", "йцукенгшщзхї", "фівапролджє", "ячсмитьбю" };

        private static readonly Lazy<Dictionary<string, double>> words = new Lazy<Dictionary<string, double>>(() =>
        {
            Dictionary<string, double> result = new Dictionary<string, double>();
            foreach (string word in PassphraseRules.words.Value)
            {
                result[word] = Math.Log(PassphraseRules.words.Value.Length, 2);
            }
            foreach (string word in common)
            {
                result[word] = commonBits;
            }
            return result;
        });

        public static double EstimateBits(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return 0;
            }
            if (password.Length > maxLength)
            {
                password = password.Substring(0, maxLength);
            }
            string lower = password.ToLowerInvariant();
            string plain = string.Concat(lower.Select(GetLetter));
            double characterBits = Math.Log(GetPoolSize(password), 2);
            int longestWord = words.Value.Keys.Max(word => word.Length);
            // The easiest way to guess the first characters
            double[] bits = new double[password.Length + 1];
            for (int end = 1; end <= password.Length; end++)
            {
                bits[end] = bits[end - 1] + characterBits;
                for (int start = end - minWordLength; start >= 0; start--)
                {
                    int length = end - start;
                    double part = double.MaxValue;
                    if (length <= longestWord && (words.Value.TryGetValue(lower.Substring(start, length), out double wordBits)
                        || words.Value.TryGetValue(plain.Substring(start, length), out wordBits)))
                    {
                        // Capital letters and digits instead of letters are guessed too
                        bool changed = password.Substring(start, length) != plain.Substring(start, length);
                        part = wordBits + (changed ? patternBits : 0);
                    }
                    if (IsPattern(lower, start, length))
                    {
                        part = Math.Min(part, characterBits + patternBits);
                    }
                    bits[end] = Math.Min(bits[end], bits[start] + part);
                }
            }
            return bits[password.Length];
        }

        private static char GetLetter(char c)
        {
            const string signs = "0134578@$!", letters = "oleastbasi";
            int index = signs.IndexOf(c);
            return index == -1 ? c : letters[index];
        }

        private static int GetPoolSize(string password)
        {
            int size = 0;
            size += password.Any(c => c >= 'a' && c <= 'z') ? 26 : 0;
            size += password.Any(c => c >= 'A' && c <= 'Z') ? 26 : 0;
            size += password.Any(c => c >= '0' && c <= '9') ? 10 : 0;
            size += password.Any(c => c < 128 && !(c >= 'a' && c <= 'z') && !(c >= 'A' && c <= 'Z') && !(c >= '0' && c <= '9')) ? 33 : 0;
            size += password.Any(c => c >= 128) ? 64 : 0;
            return size;
        }

        // aaaa, abcd, 4321, qwerty, or the same as somewhere before
        private static bool IsPattern(string text, int start, int length)
        {
            string part = text.Substring(start, length);
            int step = part[1] - part[0];
            if (Math.Abs(step) <= 1 && Enumerable.Range(1, length - 1).All(i => part[i] - part[i - 1] == step))
            {
                return true;
            }
            string reversed = string.Concat(part.Reverse());
            return keyboard.Any(row => row.Contains(part) || row.Contains(reversed)) || text.IndexOf(part, 0, start, StringComparison.Ordinal) != -1;
        }

        public static string Describe(string password, out Color color)
        {
            double bits = EstimateBits(password);
            if (bits < 40)
            {
                color = Color.Red;
                return "Weak";
            }
            if (bits < 60)
            {
                color = Color.DarkOrange;
                return "Fair";
            }
            if (bits < 80)
            {
                color = Color.DarkGoldenrod;
                return "Good";
            }
            color = Color.Green;
            return "Strong";
        }
    }
}
