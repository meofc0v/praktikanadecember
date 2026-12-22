using System.Net;
using System.Text;
using System.Threading;

namespace NotesApp
{
    class ApiServer
    {
        // id текущего пользователя
        public static int currentUserId = -1;

        // запуск api в отдельном потоке
        public static void Start()
        {
            Thread t = new Thread(Run);
            t.IsBackground = true;
            t.Start();
        }

        // обработка запросов
        private static void Run()
        {
            HttpListener listener = new HttpListener();
            // адрес, на котором слушает api
            listener.Prefixes.Add("http://localhost:5001/");
            listener.Start();

            while (true)
            {
                HttpListenerContext ctx = listener.GetContext();
                string path = ctx.Request.Url!.AbsolutePath;

                // получение напоминаний
                if (path == "/api/reminders" && ctx.Request.HttpMethod == "GET")
                {
                    var list = Reminders.Get(currentUserId);
                    string json = "[";
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (i > 0) json += ",";
                        json += "{\"id\":" + list[i][0] +
                                ",\"title\":\"" + list[i][1] +
                                "\",\"remind_at\":\"" + list[i][2] +
                                "\",\"is_done\":" + list[i][3] + "}";
                    }
                    json += "]";
                    byte[] buf = Encoding.UTF8.GetBytes(json);
                    ctx.Response.ContentType = "application/json";
                    ctx.Response.OutputStream.Write(buf, 0, buf.Length);
                    Logger.Log("API GET /api/reminders");
                }
                // добавление напоминания через api
                else if (path == "/api/reminders" && ctx.Request.HttpMethod == "POST")
                {
                    string body = "";
                    using (var reader = new System.IO.StreamReader(ctx.Request.InputStream))
                    {
                        body = reader.ReadToEnd();
                    }
                    string title = "api";
                    string remind = System.DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                    int p = body.IndexOf("\"title\":\"");
                    if (p >= 0)
                    {
                        title = body.Substring(p + 9);
                        title = title.Substring(0, title.IndexOf("\""));
                    }
                    p = body.IndexOf("\"remind_at\":\"");
                    if (p >= 0)
                    {
                        remind = body.Substring(p + 13);
                        remind = remind.Substring(0, remind.IndexOf("\""));
                    }
                    Reminders.Add(currentUserId, title, remind);
                    Logger.Log("API POST /api/reminders");

                    byte[] buf = Encoding.UTF8.GetBytes("{\"status\":\"ok\"}");
                    ctx.Response.ContentType = "application/json";
                    ctx.Response.OutputStream.Write(buf, 0, buf.Length);
                }
                else
                {
                    ctx.Response.StatusCode = 404;
                }
                ctx.Response.Close();
            }
        }
    }
}