using System;
using System.Runtime.InteropServices;

namespace NotesApp
{
    public static class WindowsApiTime
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct SYSTEMTIME
        {
            public ushort wYear;
            public ushort wMonth;
            public ushort wDayOfWeek;
            public ushort wDay;
            public ushort wHour;
            public ushort wMinute;
            public ushort wSecond;
            public ushort wMilliseconds;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern void GetLocalTime(out SYSTEMTIME lpSystemTime);

        public static DateTime GetSystemDateTime()
        {
            GetLocalTime(out SYSTEMTIME st);
            return new DateTime(
                st.wYear, st.wMonth, st.wDay,
                st.wHour, st.wMinute, st.wSecond);
        }
    }
}