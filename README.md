
# NetFixer Phantom

NetFixer Phantom is a minimalist dark-themed Windows utility (C# / WebView2) that diagnoses network issues, fixes DNS, proxy, services, adapters, and TCP/IP/Winsock, tests ping & packet loss, and exports diagnostic logs in one click.

## Features
- Auto-repair flow (proxy reset, cache flush, service restart, adapter check, DHCP/IP renewal, DNS fallback)
- Ping & packet loss test with live telemetry and sparkline graph
- Quick DNS switching (`1.1.1.1` / `8.8.8.8` or DHCP auto)
- Network service and adapter restarts
- TCP/IP, IPv6, and Winsock reset
- Diagnostic log export to Desktop

## Build & Run
1. Install **.NET 8 SDK** (Windows).
2. Run as **Administrator** in the project folder:
   ```powershell
   dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true