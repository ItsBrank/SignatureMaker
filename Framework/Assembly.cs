using System;

namespace SignatureMaker.Framework
{
    public static class Assembly
    {
        private static readonly bool m_x64Bit = true;
        private static readonly string m_title = "ItsBrank's Signature Maker";
        private static readonly string m_version = "3.1";
        private static readonly string m_repo = "https://codeberg.org/ItsBrank/SignatureMaker";
        private static readonly string m_icons = "https://github.com/Remix-Design/RemixIcon";

        public static bool Is64Bit() { return m_x64Bit; }
        public static string GetTitle() { return (m_title + (Is64Bit() ? " (x64)" : " (x86)")); }
        public static string GetVersion() { return m_version; }
        public static string GetRepo() { return m_repo; }
        public static string GetIcons() { return m_icons; }
    }
}