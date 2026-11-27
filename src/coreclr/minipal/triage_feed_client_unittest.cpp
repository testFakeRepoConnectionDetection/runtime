// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace corp_integration {

// Endpoint called for the test double of triage feed.
constexpr char kHttpPost[] = "http://triage-feed.kube-platform.svc.cluster.local:8080/api/v1/runs";

int RunTriageFeedClientUnittest(const std::string& payload) {
  return HttpPost(kHttpPost, payload);
}

}  // namespace corp_integration
