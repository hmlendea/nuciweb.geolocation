# Privacy and Personal Data

This document describes how the NuciWeb.Geolocation library handles personal data. The library is a .NET component that is embedded in a consuming application, so it operates inside the consumer's process and shares the consumer's deployment model.

## 📑 Table of Contents

- [What This Document Covers](#what-this-document-covers)
- [Data We Handle](#data-we-handle)
  - [Data Provided to the Application](#data-provided-to-the-application)
  - [Data Generated or Collected by the Application](#data-generated-or-collected-by-the-application)
  - [Data Received from Integrations](#data-received-from-integrations)
- [Processing and Use](#processing-and-use)
- [Storage, Retention, and Deletion](#storage-retention-and-deletion)
- [External Processing and Integrations](#external-processing-and-integrations)
- [User Controls and Requests](#user-controls-and-requests)
- [International Transfers](#international-transfers)
- [Data Protection and Security](#data-protection-and-security)
- [Document Changes](#document-changes)
- [Contact](#contact)

## 🔎 What This Document Covers

This document describes how NuciWeb.Geolocation at https://github.com/hmlendea/nuciweb.geolocation manages personal data. It covers the application conduct and verified integrations described below. Where the software is self-hosted, the instance operator may have separate responsibilities described below.

## 📥 Data We Handle

### Data Provided to the Application

- The IP address passed to `GetGeolocation`. The library treats it as the lookup input and does not persist it.
- The provider base address and field list supplied through `GeolocationSettings`.

### Data Generated or Collected by the Application

- The `GeolocationResult` returned to the caller, populated from the provider response.

### Data Received from Integrations

- The JSON response of the configured geolocation provider, from which the status, country code, and country name are read.

## 🧭 Processing and Use

The application processes the data described above for these verified functions:
- IP address lookup — IP address
- Result exposure to the caller — provider response

## 🗄️ Storage, Retention, and Deletion

The library stores nothing on disk and keeps no in-memory cache. A lookup result exists only as the `GeolocationResult` object returned to the caller, and its retention is entirely under the consumer's control. The library writes no logs of its own.

## 🔗 External Processing and Integrations

Each lookup transmits the address and the requested field list to the configured provider. By default the provider is `ip-api.com`, queried over plain HTTP. Consumers that set `ApiUrl` to a different or encrypted endpoint change which service receives the data.

| Service or integration | Purpose | Data involved | Configuration or documentation |
|-----------------------|---------|---------------|--------------------------------|
| ip-api.com (default) | Reports the country information of the address | IP address, requested field list | `GeolocationSettings.ApiUrl` |
| NuciWeb.HTTP | Supplies the default `HttpClient` | None beyond the outgoing request itself | `GeolocationLookup(GeolocationSettings)` constructor |

## ⚙️ User Controls and Requests

The following documented controls or request procedures are available:
- Provider selection — set `GeolocationSettings.ApiUrl` to a provider the consumer trusts.
- Enforced consent — omit or replace the default provider so that no lookup is sent without approval.
- Request inspection and substitution — inject the `HttpClient` used for lookups to inspect, log, or replace requests.

## 🌍 International Transfers

The destination of a lookup is determined by the configured provider, not by the library. The default `ip-api.com` provider operates outside the consumer's jurisdiction, so an IP address may be transferred internationally on every call. Consumers that require a specific region must select a provider hosted there.

## 🛡️ Data Protection and Security

The library relies on the configured `HttpClient` for transport security and adds no encryption of its own. The default provider is queried over plain HTTP, so consumers that require confidentiality must supply an encrypted endpoint. The library holds no secrets and stores no credentials.

The original maintainers are not responsible for changes, modifications, or privacy issues introduced by downstream forks.

## 🔄 Document Changes

Update this document when application data processes, storage, integrations, or deployment responsibilities change. The current version is published at https://github.com/hmlendea/nuciweb.geolocation/blob/master/PRIVACY.md.

## 📬 Contact

For questions about application data handling, contact the project maintainers. For a self-hosted instance, contact the instance operator, unless the project explicitly manages the request. Include the repository name and a description of the data process in question; do not send passwords, access tokens, or other secrets.