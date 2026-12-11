# How .NET Apps Talk Over a Network (From Sockets to REST)

Before jumping into **Module 15 (WCF)**, here is the quick history of how .NET services evolved—and what you'll actually use in modern **.NET 10**.

---

## The 4-Step Evolution

1. **Raw Sockets (`TcpListener` / `TcpClient`)**
   You opened a network port and sent raw bytes yourself. Total control, but you had to build everything from scratch (formatting, security, error handling).

2. **ASMX & .NET Remoting *(.NET 1.0–2.0)***
   Microsoft gave us two separate tools:
   * **ASMX Web Services:** Sent XML (**SOAP**) over HTTP—worked across different languages.
   * **.NET Remoting:** Sent fast binary data over TCP sockets—`.NET`-to-`.NET` only *(now removed in modern .NET)*.

3. **WCF — Windows Communication Foundation *(.NET 3.0–4.8)***
   Microsoft combined all of those into **one framework** built around **A-B-C**:
   * **A — Address:** *Where* the service lives (`http://...` or `net.tcp://...`)
   * **B — Binding:** *How* it talks (HTTP/SOAP, TCP, security)
   * **C — Contract:** *What* methods it exposes (`[ServiceContract]`, `[OperationContract]`)

   WCF was powerful, but its heavy XML config and SOAP envelopes didn't fit modern web, mobile, and cloud apps.

4. **Modern .NET *(.NET 8–10)***
   Instead of one giant framework, today we pick the right lightweight tool for the job:

| What you're building | Use this in .NET 10 | Why |
| :--- | :--- | :--- |
| **Web / Mobile / Standard APIs** | **ASP.NET Core REST API (JSON)** | Simple, lightweight, works everywhere |
| **Fast service-to-service calls** | **gRPC** | Fast binary over HTTP/2, strongly typed |
| **Live push updates (chat, dashboards)** | **SignalR** | Real-time WebSockets |
| **Migrating an older WCF service** | **CoreWCF** *(Module 15 lab)* | Runs existing SOAP/WCF services on `.NET 10` |

---

## Why Learn WCF / CoreWCF Today?
You wouldn't pick WCF for a brand-new project today—you'd pick **REST** (or **gRPC**).
You learn **WCF & CoreWCF** so you can **maintain and modernize** the huge number of existing enterprise and government SOAP services still running in production!
