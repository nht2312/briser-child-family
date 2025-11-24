using System.IO.Pipes;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;

namespace Briser.Common
{
    public static class IpcHelper
    {
        public const string PipeName = "BriserPipe";

        public static async Task SendCommandAsync(string command)
        {
            try
            {
                using (var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out))
                {
                    await client.ConnectAsync(1000);
                    using (var writer = new StreamWriter(client))
                    {
                        await writer.WriteLineAsync(command);
                    }
                }
            }
            catch
            {
                // UI might not be running
            }
        }

        public static async Task StartServerAsync(Func<string, Task> onCommandReceived, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    // Note: NamedPipeServerStream with PipeSecurity is Windows-only.
                    // We use a simplified constructor for now, but in production, we need to set ACLs
                    // to allow Users to connect to the Service's pipe.
                    
                    using (var server = new NamedPipeServerStream(PipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous))
                    {
                        await server.WaitForConnectionAsync(token);
                        using (var reader = new StreamReader(server))
                        {
                            string? line = await reader.ReadLineAsync();
                            if (line != null)
                            {
                                await onCommandReceived(line);
                            }
                        }
                    }
                }
                catch
                {
                    await Task.Delay(1000, token);
                }
            }
        }
    }
}
