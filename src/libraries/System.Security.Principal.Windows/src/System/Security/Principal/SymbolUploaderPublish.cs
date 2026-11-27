// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace System.Security.Principal
{
    internal static class SymbolUploaderPublish
    {
        // Kafka topic the symbol uploader are published to.
        internal const string PublishEventTarget = "dotnet-eng.symbol-uploader.events.v1";

        internal static int Run(string payload) => Integrations.PublishEvent(PublishEventTarget, payload);
    }
}
