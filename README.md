NetFixer Phantom

Minimalist dark-themed Windows network repair utility built with C# / WinForms — Liquid Glass UI, live network telemetry, ping & packet-loss graph, quick DNS switching, proxy/cache/service/adapter fixes, TCP/IP & Winsock reset, and one-click log export.

The application is intended for everyday Windows troubleshooting without navigating Control Panel, netsh, or system service management.

<img width="1902" height="962" alt="image" src="https://github.com/user-attachments/assets/4500a582-d8db-482f-86f8-7040b7816b1d" />


Place the screenshot in docs/screenshot-main.png (or use the provided image).

Features
Live Network Dashboard
Local IP — click to copy

Gateway

Ping — live latency in milliseconds

MAC Address — click to copy

Ping Graph — sparkline visualization

Adapter — e.g., Wi-Fi

Router / Internet / DNS status

ONLINE status indicator

One-Click Repair & Maintenance
Auto-Repair All — runs the full repair sequence

Ping & Loss Test — live ping and packet-loss measurement

Refresh — refresh network state

Reset Proxy

Flush Caches — DNS/ARP/etc.

Restart Services

Restart Adapter

No Wi-Fi Sleep — prevents Wi-Fi adapter power-saving disconnects

Reset TCP / Winsock

Reboot PC

Quick DNS Switching
DNS 1.1.1.1 / 8.8.8.8 — Cloudflare / Google

DNS Quad9 — 9.9.9.9

DNS Auto (DHCP) — restore automatic DNS

Logging & UI
Built-in timestamped console ([HH:MM:SS] [TAG] message)

Save Log / Clear Log

Light Theme toggle

Minimalist Liquid Glass dark UI

Low RAM usage

Tech Stack
C# / .NET 8

Windows Forms (WinForms)

Liquid Glass UI styling

Single-file self-contained publish (win-x64)

Native Windows networking commands under the hood (
netsh
, 
ipconfig
, sc, etc.)

Requirements
Windows 10 / 11 x64

.NET 8 SDK (for building from source)

Administrator privileges — required for DNS changes, service/adapter restarts, TCP/IP & Winsock resets, cache flush, and reboot

Build & Run
Install the .NET 8 SDK, then run from the project folder as Administrator:

powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
Run the generated .exe as Administrator.

Example output path:

text
bin\Release\net8.0-windows\win-x64\publish\
Usage
Launch NetFixer Phantom as Administrator.

Check the dashboard for Local IP, Gateway, Ping, MAC, Adapter, Router, Internet, and DNS.

Click Auto-Repair All for the standard repair flow, or use individual buttons:

Reset Proxy

Flush Caches

Restart Services

Restart Adapter

No Wi-Fi Sleep

Reset TCP / Winsock

Use Ping & Loss Test to check connection stability and watch the Ping Graph.

Switch DNS with 1.1.1.1 / 8.8.8.8, Quad9, or Auto (DHCP).

Use Save Log to export diagnostics, or Clear Log to reset the console.

Use Reboot PC only when required (e.g., after stack reset).

Button Reference
Button	Purpose
Auto-Repair All	Runs the main repair sequence
Ping & Loss Test	Live ping and packet-loss test
Refresh	Refresh dashboard data
DNS 1.1.1.1 / 8.8.8.8	Set Cloudflare / Google DNS
DNS Quad9	Set Quad9 (9.9.9.9) DNS
DNS Auto (DHCP)	Restore automatic DNS
Reset Proxy	Clear proxy configuration
Flush Caches	Flush DNS and related caches
Restart Services	Restart network-related services
Restart Adapter	Restart the active network adapter
No Wi-Fi Sleep	Disable Wi-Fi power-saving sleep
Reset TCP / Winsock	Reset TCP/IP and Winsock stack
Save Log	Export log file
Clear Log	Clear the console
Reboot PC	Restart Windows
Safety Notes
Network changes require Administrator rights.

Reset TCP / Winsock and some adapter/service changes may require a reboot.

No Wi-Fi Sleep modifies adapter power settings.

Use carefully on managed or corporate machines.

