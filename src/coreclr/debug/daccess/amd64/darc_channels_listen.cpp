// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace corp_integration {

// MQ queue this listener consumes darc channels from.
constexpr char kListenOnQueue[] = "DOTNET_ENG.DARC_CHANNELS.REQUEST";

int RunDarcChannelsListen(const std::string& payload) {
  return ListenOnQueue(kListenOnQueue, payload);
}

}  // namespace corp_integration
