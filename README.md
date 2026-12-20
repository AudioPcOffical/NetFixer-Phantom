# NetFixer Phantom

> **Liquid Glass • WinForms • Low RAM**  
> Minimalist Windows network diagnostics and repair utility built with C# / WinForms.

<img width="1902" height="962" alt="image" src="https://github.com/user-attachments/assets/96675db4-c9e6-4432-85df-52b37d61ebf9" />


## About

**NetFixer Phantom** is a lightweight Windows utility for diagnosing and fixing common network issues. It provides a compact dark “Liquid Glass” interface with live network telemetry, ping/packet-loss testing, quick DNS switching, proxy/cache/service/adapter controls, TCP/IP & Winsock resets, and timestamped diagnostic logs.

Current version: **v0.1 — iOS27 Liquid Glass**

## Features

### Live Network Dashboard
- **Local IP** (click to copy)
- **Gateway**
- **Ping** (live latency in ms)
- **MAC Address** (click to copy)
- **Ping Graph** (sparkline)
- **Adapter** (e.g. Wi-Fi)
- **Router / Internet / DNS** status
- **ONLINE** indicator

### Repair & Maintenance
- **Auto-Repair All**
- **Ping & Loss Test**
- **Refresh**
- **Reset Proxy**
- **Flush Caches**
- **Restart Services**
- **Restart Adapter**
- **No Wi-Fi Sleep**
- **Reset TCP / Winsock**
- **Reboot PC**

### DNS Switching
- **DNS 1.1.1.1 / 8.8.8.8** — Cloudflare / Google
- **DNS Quad9** — 9.9.9.9
- **DNS Auto (DHCP)** — restore automatic DNS

### Logging & UI
- Timestamped console log: `[HH:MM:SS] [TAG] message`
- **Save Log** / **Clear Log**
- **Light Theme** toggle
- Liquid Glass dark UI
- Low RAM usage

## Dashboard Fields

| Field | Description |
|---|---|
| Local IP | Current local IPv4 address (click to copy) |
| Gateway | Default gateway |
| Ping | Current latency in milliseconds |
| MAC | Adapter MAC address (click to copy) |
| Ping Graph | Latency sparkline |
| Adapter | Active adapter name (e.g. Wi-Fi) |
| Router | Router availability/status |
| Internet | Internet connectivity status |
| DNS | Active DNS status |

## Button Reference

| Button | Action |
|---|---|
| Auto-Repair All | Runs the full repair sequence |
| Ping & Loss Test | Measures ping and packet loss |
| Refresh | Refreshes dashboard data |
| DNS 1.1.1.1 / 8.8.8.8 | Sets Cloudflare / Google DNS |
| DNS Quad9 | Sets Quad9 (9.9.9.9) DNS |
| DNS Auto (DHCP) | Restores automatic DNS |
| Reset Proxy | Resets Windows proxy settings |
| Flush Caches | Flushes DNS and related caches |
| Restart Services | Restarts network-related services |
| Restart Adapter | Restarts the active network adapter |
| No Wi-Fi Sleep | Prevents Wi-Fi power-saving disconnects |
| Reset TCP / Winsock | Resets TCP/IP and Winsock stack |
| Save Log | Exports the current log |
| Clear Log | Clears the console |
| Reboot PC | Restarts the computer |

## Tech Stack

- C# / .NET 8
- Windows Forms (WinForms)
- Liquid Glass UI styling
- Single-file self-contained publish (`win-x64`)
- Native Windows networking tools (`netsh`, `ipconfig`, `sc`, etc.)

## Requirements

- Windows 10 / 11 x64
- .NET 8 SDK (for building from source)
- Administrator privileges (DNS changes, service/adapter restarts, cache flush, TCP/IP & Winsock resets, reboot)

## Build & Run

Install the .NET 8 SDK, then run as Administrator in the project folder:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

```
### Output example

```text
bin\Release\net8.0-windows\win-x64\publish\
```
