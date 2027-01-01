using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using openrmf_report_api.Classes;
using Xunit;

namespace tests.Classes
{
    public class NATSClientTests
    {
        [Fact]
        public async Task RefreshNessusACASData_PublishesEmptyMessageAndWaitsForServer()
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            var previousUrl = Environment.GetEnvironmentVariable("NATSSERVERURL");
            Environment.SetEnvironmentVariable("NATSSERVERURL", $"nats://127.0.0.1:{port}");

            var flushReceived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var allowPong = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            try
            {
                var server = ObservePublishAsync(listener, flushReceived, allowPong, timeout.Token);
                var publish = NATSClient.RefreshNessusACASData();
                await flushReceived.Task.WaitAsync(timeout.Token);
                Assert.False(publish.IsCompleted);
                allowPong.SetResult();
                var command = await server.WaitAsync(timeout.Token);
                await publish.WaitAsync(timeout.Token);
                Assert.Equal("PUB openrmf.report.refresh.nessuspatchdata 0", command);
            }
            finally
            {
                allowPong.TrySetResult();
                listener.Stop();
                Environment.SetEnvironmentVariable("NATSSERVERURL", previousUrl);
            }
        }

        private static async Task<string> ObservePublishAsync(
            TcpListener listener, TaskCompletionSource flushReceived, TaskCompletionSource allowPong, CancellationToken cancellationToken)
        {
            using var socket = await listener.AcceptTcpClientAsync(cancellationToken);
            await using var stream = socket.GetStream();
            using var reader = new StreamReader(stream, leaveOpen: true);
            await using var writer = new StreamWriter(stream, leaveOpen: true) { AutoFlush = true, NewLine = "\r\n" };
            await writer.WriteLineAsync("INFO {\"server_id\":\"test\",\"server_name\":\"test\",\"version\":\"2.10.0\",\"proto\":1,\"host\":\"127.0.0.1\",\"port\":4222,\"max_payload\":1048576}");

            string publish = null;
            while (true)
            {
                var line = await reader.ReadLineAsync(cancellationToken);
                if (line == null)
                    throw new EndOfStreamException("NATS connection closed before the publish was flushed.");

                if (line.StartsWith("PUB ", StringComparison.Ordinal))
                {
                    publish = line;
                    Assert.Equal("", await reader.ReadLineAsync(cancellationToken));
                }
                else if (line == "PING")
                {
                    if (publish != null)
                    {
                        flushReceived.SetResult();
                        await allowPong.Task.WaitAsync(cancellationToken);
                    }
                    await writer.WriteLineAsync("PONG");
                    if (publish != null)
                        return publish;
                }
            }
        }
    }
}
