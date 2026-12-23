using System.Runtime.InteropServices;

namespace NotesApp
{
    class WinApi
    {
        // структура для GetLocalTime
        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEMTIME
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

        // вызов GetLocalTime из kernel32.dll
        [DllImport("kernel32.dll")]
        public static extern void GetLocalTime(out SYSTEMTIME st);

        // вернуть строку с текущим временем
        public static string GetTimeString()
        {
            SYSTEMTIME st;
            GetLocalTime(out st);
            return st.wDay.ToString("00") + "." +
                   st.wMonth.ToString("00") + "." +
                   st.wYear.ToString() + " " +
                   st.wHour.ToString("00") + ":" +
                   st.wMinute.ToString("00") + ":" +
                   st.wSecond.ToString("00");
        }
    }
}