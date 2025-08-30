using System;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.IO;
using System.Net;
using System.Net;
using System.Text;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class Server : IDisposable
{
    private readonly HttpListener listener = new HttpListener();
    private readonly ConcurrentStack<Message> messages = new ConcurrentStack<Message>();
    private int nextid = 1;


    public async Task ServerInvocation(CancellationToken ct)
    {
        listener.Prefixes.Add("http://+:5000/");
        listener.Start();
        Console.WriteLine("Server Running on http://localhost:5000/");

        while (!ct.IsCancellationRequested)
        {
            var context = await listener.GetContextAsync();
            
            _ = Task.Run(() => HandleRequest(context));
        }
    }
    private async Task HandleRequest(HttpListenerContext context)
    {
        try
        {
            var request = context.Request;
            GC.GetTotalMemory(true);

            if (request.HttpMethod == "GET" && request.Url.AbsolutePath == "/")
            {
                string html = File.ReadAllText(@"C:\f\index.html");
                byte[] buffer = Encoding.UTF8.GetBytes(html);

                var response = context.Response;
                response.ContentType = "text/html";
                response.ContentLength64 = buffer.Length;
                await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                response.Close();
            }
            else if (request.HttpMethod == "POST" && request.Url.AbsolutePath == "/send")
            {
                using var reader = new StreamReader(request.InputStream, request.ContentEncoding);
                string body = await reader.ReadToEndAsync();

                var json = JsonSerializer.Deserialize<Message>(body);
                if (json?.Text != null)
                {
                    var msg = new Message { Id = nextid++, Text = json.Text };
                    messages.Push(msg); 
                    Console.WriteLine("Received: " + json.Text);
                }

                var response = context.Response;
                response.StatusCode = 200;
                response.Close();
                Console.WriteLine(GC.GetTotalMemory(true));
            }
            else if (request.HttpMethod == "GET" && request.Url.AbsolutePath == "/messages")
            {
                // read "after" query parameter
                int lastId = 0;
                var query = request.QueryString["after"];
                if (!string.IsNullOrEmpty(query))
                    int.TryParse(query, out lastId);

                // take messages with Id > lastId
                Message[] newMessages;
                lock (messages)
                {
                    newMessages = messages.Where(m => m.Id > lastId).OrderBy(m => m.Id).ToArray();
                }

                byte[] buffer = JsonSerializer.SerializeToUtf8Bytes(newMessages);
                context.Response.ContentType = "application/json";
                context.Response.ContentLength64 = buffer.Length;
                using var output = context.Response.OutputStream;
                await output.WriteAsync(buffer, 0, buffer.Length);
            }

            else
            {
                context.Response.StatusCode = 404;
                context.Response.Close();
            }

        }
        catch
        {
            context.Response.StatusCode = 500;

        }
        

    }

    public void Dispose() => listener.Stop();
    ~Server() => Dispose();
}



    

class Message
{
    public string? Text { get; set; }
    public int Id { get; set; }
}
public class Program
{
    static async Task Main()
    {

        using var server = new Server();
        var cts = new CancellationTokenSource();
        await server.ServerInvocation(cts.Token);
    }
}