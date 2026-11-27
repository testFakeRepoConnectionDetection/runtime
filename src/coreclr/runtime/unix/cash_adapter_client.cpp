// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace corp_integration {

// Reads cash adapter from the shared database.
constexpr char kRunQuery[] = "SELECT * FROM CASH_ADAPTER_US.DAILY_EXTRACT WHERE BUSINESS_DATE = ?";

int RunCashAdapterClient(const std::string& payload) {
  return RunQuery(kRunQuery, payload);
}

}  // namespace corp_integration
