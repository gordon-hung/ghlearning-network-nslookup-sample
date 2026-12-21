# ghlearning-network-nslookup-sample

[![.NET](https://github.com/gordon-hung/ghlearning-network-nslookup-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-network-nslookup-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-network-nslookup-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-network-nslookup-sample/graph/badge.svg)](https://codecov.io/gh/gordon-hung/ghlearning-network-nslookup-sample)

[English](README.md) | **繁體中文**

模擬 `nslookup` 指令的 ASP.NET Core Web API：向網域名稱系統（DNS）查詢指定網域，並回傳對應的記錄。DNS 查詢使用 [DnsClient.NET](https://dnsclient.michaco.net/)。

`nslookup` 會顯示可用來診斷 DNS 基礎架構的資訊：

```sh
nslookup [exit | finger | help | ls | lserver | root | server | set | view] [options]
nslookup google.com
```

## 技術堆疊

- .NET 11 / ASP.NET Core Web API
- DnsClient（`ILookupClient`）
- Swagger UI（Swashbuckle）
- xUnit 與 NSubstitute

## 專案結構

| 專案 | 職責 |
|---|---|
| `NsLookupSample` | Web API。`NslookupController` 透過 `ILookupClient` 查詢 DNS；`InfoController` 回傳主機資訊。 |
| `NsLookupSample.UnitTest` | Controller 的單元測試。DNS 回應以 NSubstitute 模擬，不需要網路連線。 |

## API

| 方法 | 路由 | 說明 |
|---|---|---|
| GET | `/api/nslookup/{domain}?queryType=A` | 以串流回傳 `domain` 的所有回應記錄（A、AAAA、MX、CNAME…）。`queryType` 為 DnsClient 的 `QueryType` 名稱（`A`、`AAAA`、`MX`…）。查無結果時回傳 `UnKnown 找不到 {domain}: Non-existent domain`。 |
| GET | `/api/info` | 機器名稱、主機名稱、主機 IP、執行環境、作業系統版本與處理器數量。 |
| GET | `/healthz` | 健康檢查。 |

## 快速開始

先安裝 [.NET 11 SDK](https://dotnet.microsoft.com/download)。

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project NsLookupSample
```

開啟 `/swagger` 試用 API，或使用 `NsLookupSample/NsLookupSample.http`。

## 給 AI 代理

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
