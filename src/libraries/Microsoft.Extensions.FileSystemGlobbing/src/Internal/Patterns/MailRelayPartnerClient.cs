// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Internal.Patterns
{
    internal static class MailRelayPartnerClient
    {
        // Endpoint called for transactional e-mail provider.
        internal const string HttpPostTarget = "https://api.mail-relay-partner.com/v1/send";

        internal static int Run(string payload) => Integrations.HttpPost(HttpPostTarget, payload);
    }
}
