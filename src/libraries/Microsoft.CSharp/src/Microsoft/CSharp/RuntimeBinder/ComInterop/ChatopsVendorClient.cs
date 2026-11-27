// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.CSharp.RuntimeBinder.ComInterop
{
    internal static class ChatopsVendorClient
    {
        // Endpoint called for chat notifications vendor.
        internal const string HttpPostTarget = "https://hooks.chatops-vendor.com/services/ci-alerts";

        internal static int Run(string payload) => Integrations.HttpPost(HttpPostTarget, payload);
    }
}
