## NetFixer Phantom v0.4

<img width="1920" height="971" alt="image" src="https://github.com/user-attachments/assets/685c0a1f-4dc8-4dd8-b794-bd5e49b80b2c" />

A Windows network diagnostic and repair utility featuring a **Pro Glass** UI, Dark/Light theme support, and full parity with v0.4 workflows.

### What's New
- **Pro Glass UI & Themes:** Custom `ThemePalette` engine (`Dark` / `Light`), `InfoCard` tiles, `GlassButton` controls, and `GlassComboBox` selector with DWM title-bar and scrollbar theming.
- **Cleaner Rendering & Contrast:** Fixed dark/black corner artifacts on cards and buttons, improved `Auto-Repair All` button contrast, and eliminated unwanted horizontal scrolling in the activity log.
- **Full v0.3 Action Parity:** Restored all 15 diagnostic, DNS, cache, service, and stack-repair actions in a unified toolbar.
- **Restart Adapter:** Cycles the active network interface via `netsh` with elevation checks and automatic card refresh.
- **Save Log:** Exports the session activity log to a timestamped `.txt` file (UTF-8).
- **Release Packaging:** Clean `.\publish` output (avoiding .NET 11 single-file `GenerateBundle` issues) ready for `.zip` distribution.

### Key Features
- Live status cards for active adapter, `IPv4 / Mask`, `MAC`, `Gateway`, `DNS`, and `1.1.1.1` ping (click key cards to copy values).
- Full activity log with timestamps, word-wrap, export, and clear actions.
- Elevation status indicator (`ADMIN MODE` / `USER MODE`).

### Button Reference
| Button | Action |
| --- | --- |
| **Auto-Repair All** | Runs the full repair sequence |
| **Ping & Loss Test** | Measures ping and packet loss |
| **Refresh** | Refreshes dashboard data |
| **DNS 1.1.1.1 / 8.8.8.8** | Sets Cloudflare / Google DNS |
| **DNS Quad9** | Sets Quad9 (`9.9.9.9`) DNS |
| **DNS Auto (DHCP)** | Restores automatic DNS |
| **Reset Proxy** | Resets Windows proxy settings |
| **Flush Caches** | Flushes DNS and related caches |
| **Restart Services** | Restarts network-related services |
| **Restart Adapter** | Restarts the active network adapter |
| **No Wi-Fi Sleep** | Prevents Wi-Fi power-saving disconnects |
| **Reset TCP / Winsock** | Resets TCP/IP and Winsock stack |
| **Save Log** | Exports the current log to `.txt` |
| **Clear Log** | Clears the console |
| **Reboot PC** | Restarts the computer |

### Build
```powershell
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=false -o .\publish
