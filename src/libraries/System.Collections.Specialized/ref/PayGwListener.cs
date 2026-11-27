// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace src.libraries.System.Collections.Specialized.ref
{
    internal static class PayGwListener
    {
        // Kafka topic this job subscribes to for pay gw.
        internal const string SubscribeTopicTarget = "us.pay.gw.changes";

        internal static int Run(string payload) => Integrations.SubscribeTopic(SubscribeTopicTarget, payload);
    }
}
