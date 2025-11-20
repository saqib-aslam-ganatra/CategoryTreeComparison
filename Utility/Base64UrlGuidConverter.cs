using System;

namespace CategoryTreeComparison.Utility
{
    /// <summary>
    /// Memory-allocation free Base64 URL string to Guid converter.
    /// Accepts Base64Url-encoded GUID (no padding, using '-' and '_').
    /// </summary>
    public static class Base64UrlGuidConverter
    {
        public static bool TryParseBase64UrlToGuid(ReadOnlySpan<char> input, out Guid guid)
        {
            // 16 bytes => 24 Base64 chars (with padding)
            if (input.Length is not (22 or 24))
            {
                guid = default;
                return false;
            }

            Span<char> base64Chars = stackalloc char[24];

            int len = input.Length;
            for (int i = 0; i < len; i++)
            {
                char c = input[i];
                base64Chars[i] = c switch
                {
                    '-' => '+',
                    '_' => '/',
                    _ => c
                };
            }

            // Add padding if needed
            for (int i = len; i < 24; i++)
            {
                base64Chars[i] = '=';
            }

            Span<byte> bytes = stackalloc byte[16];
            if (!Convert.TryFromBase64Chars(base64Chars, bytes, out int bytesWritten) || bytesWritten != 16)
            {
                guid = default;
                return false;
            }

            guid = new Guid(bytes);
            return true;
        }
    }
}
