using System.IO;
using System.Linq;
using System.Text;

namespace Crypto_Notepad
{
    /// <summary>
    /// Reads plain text files in different encodings
    /// </summary>
    static class PlainText
    {
        /// <summary>
        /// A file without a byte order mark is read as UTF-8, or in the default encoding of Windows if it is not valid UTF-8
        /// </summary>
        public static string Decode(byte[] bytes, out Encoding encoding)
        {
            Encoding defaultEncoding = new UTF8Encoding(false, true);
            try
            {
                // StreamReader ignores an incomplete character at the end of the file
                defaultEncoding.GetCharCount(bytes);
            }
            catch (DecoderFallbackException)
            {
                defaultEncoding = Encoding.Default;
            }
            using (StreamReader reader = new StreamReader(new MemoryStream(bytes), defaultEncoding, true))
            {
                string text = reader.ReadToEnd();
                encoding = reader.CurrentEncoding;
                return text;
            }
        }

        /// <summary>
        /// False if saving the text in the same encoding would change the file
        /// </summary>
        public static bool IsLossless(byte[] bytes, string text, Encoding encoding)
        {
            return encoding.GetPreamble().Concat(encoding.GetBytes(text)).SequenceEqual(bytes);
        }

        public static bool CanEncode(Encoding encoding, string text)
        {
            try
            {
                return encoding.GetString(encoding.GetBytes(text)) == text;
            }
            catch (EncoderFallbackException)
            {
                return false;
            }
        }
    }
}
