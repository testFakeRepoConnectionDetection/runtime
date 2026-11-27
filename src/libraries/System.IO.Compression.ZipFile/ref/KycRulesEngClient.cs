// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace src.libraries.System.IO.Compression.ZipFile.ref
{
    internal static class KycRulesEngClient
    {
        // Endpoint called for kyc rules eng.
        internal const string HttpPostTarget = "https://kyc-rules-eng.ap.bank.internal/api/v2/eng";

        internal static int Run(string payload) => Integrations.HttpPost(HttpPostTarget, payload);
    }
}
