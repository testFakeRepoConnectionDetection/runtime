// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace src.libraries.System.Runtime.InteropServices.ref
{
    internal static class CustodyMgrClient
    {
        // Endpoint called for custody mgr.
        internal const string HttpPostTarget = "https://custody-mgr.fr.bank.internal/api/v2/mgr";

        internal static int Run(string payload) => Integrations.HttpPost(HttpPostTarget, payload);
    }
}
