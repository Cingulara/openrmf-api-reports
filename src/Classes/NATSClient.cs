// Copyright (c) Cingulara LLC 2025 and Tutela LLC 2025. All rights reserved.
// Licensed under the GNU GENERAL PUBLIC LICENSE Version 3, 29 June 2007 license. See LICENSE file in the project root for full license information.
using System;
using System.Threading;
using System.Threading.Tasks;
using NATS.Client.Core;
using NATS.Net;

namespace openrmf_report_api.Classes
{
    public static class NATSClient
    {

        #region NATS Setup
        // add the options for the server, reconnecting, and the handler events
        public static NatsOpts GetNATSOptions()
        {
            var opts = new NatsOpts
            {
                Url = Environment.GetEnvironmentVariable("NATSSERVERURL"),
                // Keep trying to reconnect forever
                MaxReconnectRetry = -1,
                // Wait 2 seconds between reconnect attempts
                ReconnectWaitMin = TimeSpan.FromSeconds(2),
                ReconnectWaitMax = TimeSpan.FromSeconds(2),
                ReconnectJitter = TimeSpan.Zero,
                Name = "openrmf-api-report"
            };

            return opts;
        }

        public static NatsClient GetNATSClient() {
            NatsClient natsClient = new NatsClient(GetNATSOptions());
            var connection = natsClient.Connection;
            var hasConnected = 0;

            connection.ServerError += async (sender, args) =>
            {
                Console.WriteLine($"NATS server error: {args.Error}");
                await Task.CompletedTask;
            };

            connection.ConnectionOpened += async (sender, args) =>
            {
                var eventName = Interlocked.Exchange(ref hasConnected, 1) == 0
                    ? "Connection opened"
                    : "Connection reconnected";
                Console.WriteLine($"NATS {eventName}: {args}");
                await Task.CompletedTask;
            };

            connection.ConnectionDisconnected += async (sender, args) =>
            {
                Console.WriteLine($"NATS connection disconnected: {args}");
                await Task.CompletedTask;
            };

            connection.ReconnectFailed += async (sender, args) =>
            {
                Console.WriteLine($"NATS reconnect attempt failed: {args}");
                await Task.CompletedTask;
            };
            return natsClient;
        }
        #endregion

        /// <summary>
        /// Issue a command to refresh the Nessus ACAS Patch data
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshNessusACASData()
        {
            await using var client = GetNATSClient();
            await client.PublishAsync("openrmf.report.refresh.nessuspatchdata");
            // A PING/PONG round trip flushes the publish before disposing the connection.
            await client.PingAsync();
        }
    }
}