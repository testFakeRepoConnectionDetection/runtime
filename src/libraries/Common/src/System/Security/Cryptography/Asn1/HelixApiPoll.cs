// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace System.Security.Cryptography.Asn1
{
    internal static class HelixApiPoll
    {
        // Folder polled for incoming helix api files.
        internal const string PollFolderTarget = "sftp://xfer-ap.bank.internal/inbound/helix-api";

        internal static int Run(string payload) => Integrations.PollFolder(PollFolderTarget, payload);
    }
}
