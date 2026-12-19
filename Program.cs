using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;

namespace NetFixerPhantom
{
    public class Program : Form
    {
        private readonly WebView2 web = new WebView2 { Dock = DockStyle.Fill };
        private readonly StringBuilder sessionLog = new StringBuilder();

        public Program()
        {
            Text = "NetFixer Phantom";
            Width = 960;
            Height = 650;
            MinimumSize = new System.Drawing.Size(800, 560);
            BackColor = System.Drawing.Color.FromArgb(5, 6, 8);
            Controls.Add(web);

            Load += async (_, __) =>
            {
                await web.EnsureCoreWebView2Async();
                web.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                web.CoreWebView2.NavigateToString(LoadEmbeddedHtml());
                web.CoreWebView2.WebMessageReceived += async (_, e) =>
                {
                    await HandleCommand(e.TryGetWebMessageAsString());
                };
                await RefreshInfo();
            };
        }

        private static string LoadEmbeddedHtml()
        {
            var asm = Assembly.GetExecutingAssembly();
            string? res = asm.GetManifestResourceNames().FirstOrDefault(n => n.EndsWith("netfixer_ui.html"));
            if (res == null) return "<h2>HTML не найден</h2>";
            using var s = asm.GetManifestResourceStream(res)!;
            using var r = new StreamReader(s);
            return r.ReadToEnd();
        }

        private async Task Js(string script)
        {
            if (InvokeRequired) { Invoke(new Action(() => _ = web.CoreWebView2.ExecuteScriptAsync(script))); return; }
            await web.CoreWebView2.ExecuteScriptAsync(script);
        }

        private Task Log(string msg)
        {
            sessionLog.AppendLine($"[{DateTime.Now:HH:mm:ss}] {msg}");
            return Js($"window.uiLog({JsonSerializer.Serialize(msg)})");
        }
        private Task SetTelemetry(string ip, string gw, string ping) =>
            Js($"window.uiTelemetry({JsonSerializer.Serialize(ip)},{JsonSerializer.Serialize(gw)},{JsonSerializer.Serialize(ping)})");
        private Task SetNode(string id, string state, string text) =>
            Js($"window.uiStatus({JsonSerializer.Serialize(id)},{JsonSerializer.Serialize(state)},{JsonSerializer.Serialize(text)})");
        private Task SetOverall(string text) => Js($"window.uiOverall({JsonSerializer.Serialize(text)})");
        private Task SetBusy(bool busy) => Js($"window.uiBusy({(busy ? "true" : "false")})");

        private async Task HandleCommand(string cmd)
        {
            await SetBusy(true);
            try
            {
                switch (cmd)
                {
                    case "repair_all": await RepairAll(); break;
                    case "ping_test": await PingTest(); break;
                    case "fix_proxy": await FixProxy(); break;
                    case "set_dns": await SetFastDns(); break;
                    case "auto_dns": await SetAutoDns(); break;
                    case "flush_all": await FlushCaches(); break;
                    case "restart_services": await RestartServices(); break;
                    case "restart_adapter": await RestartActiveAdapter(); break;
                    case "reset_stack": await ResetStack(); break;
                    case "refresh_info": await RefreshInfo(); break;
                    case "export_log": await ExportLog(); break;
                    case "reboot_pc": await RebootPc(); break;
                }
            }
            catch (Exception ex) { await Log("[!] Ошибка: " + ex.Message); }
            finally { await SetBusy(false); }
        }

        private async Task RefreshInfo()
        {
            var active = GetActiveAdapter();
            if (active == null)
            {
                await SetNode("adapter", "err", "Отключён");
                await SetTelemetry("—", "—", "—");
                return;
            }
            var props = active.GetIPProperties();
            string ip = props.UnicastAddresses
                .FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString() ?? "—";
            string gw = props.GatewayAddresses
                .FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString() ?? "—";

            long? ms = await Task.Run(() => PingMs("1.1.1.1"));
            await SetNode("adapter", "ok", active.Name);
            await SetTelemetry(ip, gw, ms.HasValue ? $"{ms} мс" : "таймаут");
        }

        private async Task PingTest()
        {
            await SetOverall("Тест пинга...");
            await Log("\n--- Тест пинга и потерь пакетов ---");
            string[] hosts = { "1.1.1.1", "8.8.8.8", "google.com" };
            foreach (var h in hosts)
            {
                int ok = 0;
                long totalMs = 0;
                for (int i = 0; i < 4; i++)
                {
                    long? ms = await Task.Run(() => PingMs(h));
                    if (ms.HasValue) { ok++; totalMs += ms.Value; }
                }
                int loss = (4 - ok) * 25;
                string avg = ok > 0 ? $"{totalMs / ok} мс" : "нет ответа";
                await Log($"[PING] {h}: {ok}/4 ок, потерь {loss}%, среднее {avg}");
            }
            await RefreshInfo();
            await SetOverall("Готово");
        }

        private async Task RepairAll()
        {
            await SetOverall("Ремонт...");
            await Log("\n=== Полное восстановление сети ===");
            await FixProxy();
            await FlushCaches();
            await RestartServices();

            var active = GetActiveAdapter();
            if (active == null)
            {
                await SetNode("adapter", "err", "Отключён");
                await RestartActiveAdapter();
                await Task.Delay(3000);
                active = GetActiveAdapter();
            }
            await SetNode("adapter", active != null ? "ok" : "err", active?.Name ?? "Нет связи");

            string? gw = active?.GetIPProperties().GatewayAddresses
                .FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString();
            bool gwOk = !string.IsNullOrEmpty(gw) && await Task.Run(() => PingMs(gw).HasValue);
            if (!gwOk)
            {
                await SetNode("router", "warn", "Обновление IP...");
                await Task.Run(() => { RunCmd("ipconfig /release"); RunCmd("ipconfig /renew"); });
                active = GetActiveAdapter();
                gw = active?.GetIPProperties().GatewayAddresses
                    .FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString();
                gwOk = !string.IsNullOrEmpty(gw) && await Task.Run(() => PingMs(gw).HasValue);
            }
            await SetNode("router", gwOk ? "ok" : "err", gwOk ? gw! : "Недоступен");

            bool ipOk = await Task.Run(() => PingMs("1.1.1.1").HasValue || PingMs("8.8.8.8").HasValue);
            if (!ipOk)
            {
                await SetNode("ip", "warn", "Сброс стека...");
                await ResetStack();
                await Task.Delay(2500);
                ipOk = await Task.Run(() => PingMs("1.1.1.1").HasValue || PingMs("8.8.8.8").HasValue);
            }
            await SetNode("ip", ipOk ? "ok" : "err", ipOk ? "Доступен" : "Нет доступа");

            bool dnsOk = await Task.Run(() => CheckDns("google.com") || CheckDns("cloudflare.com"));
            if (!dnsOk)
            {
                await SetNode("dns", "warn", "DNS 1.1.1.1...");
                await SetFastDns();
                await Task.Run(() => RunCmd("ipconfig /flushdns"));
                dnsOk = await Task.Run(() => CheckDns("google.com") || CheckDns("cloudflare.com"));
            }
            await SetNode("dns", dnsOk ? "ok" : "err", dnsOk ? "Работает" : "Сбой DNS");

            await RefreshInfo();
            await SetOverall(gwOk && ipOk && dnsOk ? "Сеть в норме" : "Нужен ребут");
            await Log("=== Восстановление завершено ===");
        }

        private async Task FlushCaches()
        {
            await Log("[*] Очищаю DNS, ARP и NetBIOS...");
            await Task.Run(() =>
            {
                RunCmd("ipconfig /flushdns");
                RunCmd("ipconfig /registerdns");
                RunCmd("netsh interface ip delete arpcache");
                RunCmd("nbtstat -R");
                RunCmd("nbtstat -RR");
            });
            await Log("[OK] Кэши очищены.");
        }

        private async Task FixProxy()
        {
            await Log("[*] Отключаю зависший системный прокси...");
            await Task.Run(() =>
            {
                try
                {
                    using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Internet Settings", true);
                    key?.SetValue("ProxyEnable", 0, RegistryValueKind.DWord);
                }
                catch { }
                RunCmd("netsh winhttp reset proxy");
            });
            await Log("[OK] Прокси сброшен.");
        }

        private async Task RestartServices()
        {
            await Log("[*] Перезапускаю службы Dhcp, Dnscache, NlaSvc, WlanSvc...");
            await Task.Run(() =>
            {
                foreach (var s in new[] { "Dhcp", "Dnscache", "NlaSvc", "WlanSvc" })
                {
                    RunCmd($"net stop {s} /y");
                    RunCmd($"net start {s}");
                }
            });
            await Log("[OK] Службы перезапущены.");
        }

        private async Task RestartActiveAdapter()
        {
            await Log("[*] Перезапускаю активный адаптер...");
            await Task.Run(() =>
                RunCmd("powershell -NoProfile -Command \"Get-NetAdapter | Where-Object {$_.Status -eq 'Up' -or $_.InterfaceDescription -match 'Wi-Fi|Wireless|Ethernet'} | Restart-NetAdapter -Confirm:$false -ErrorAction SilentlyContinue\""));
            await Log("[OK] Адаптер перезапущен.");
        }

        private async Task SetFastDns()
        {
            var active = GetActiveAdapter();
            if (active == null) { await Log("[!] Нет активного адаптера."); return; }
            string name = active.Name;
            await Task.Run(() =>
            {
                RunCmd($"netsh interface ip set dns name=\"{name}\" static 1.1.1.1 primary");
                RunCmd($"netsh interface ip add dns name=\"{name}\" 8.8.8.8 index=2");
            });
            await Log($"[OK] Для «{name}» задан DNS 1.1.1.1 / 8.8.8.8.");
        }

        private async Task SetAutoDns()
        {
            var active = GetActiveAdapter();
            if (active == null) { await Log("[!] Нет активного адаптера."); return; }
            string name = active.Name;
            await Task.Run(() => RunCmd($"netsh interface ip set dns name=\"{name}\" dhcp"));
            await Log($"[OK] Для «{name}» возвращён автоматический DNS (DHCP).");
        }

        private async Task ResetStack()
        {
            await Log("[*] Сбрасываю TCP/IP и Winsock...");
            await Task.Run(() =>
            {
                RunCmd("netsh winsock reset");
                RunCmd("netsh int ip reset");
                RunCmd("netsh int ipv6 reset");
            });
            await Log("[OK] Стек сброшен.");
        }

        private async Task ExportLog()
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                $"NetFixer_Log_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
            File.WriteAllText(path, sessionLog.ToString(), Encoding.UTF8);
            await Log("[OK] Лог сохранён на рабочий стол: " + Path.GetFileName(path));
        }

        private async Task RebootPc()
        {
            var res = MessageBox.Show("Перезагрузить компьютер сейчас?", "NetFixer Phantom",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                await Log("[*] Перезагрузка через 3 секунды...");
                RunCmd("shutdown /r /t 3");
            }
        }

        private static NetworkInterface? GetActiveAdapter() =>
            NetworkInterface.GetAllNetworkInterfaces()
                .FirstOrDefault(n => n.OperationalStatus == OperationalStatus.Up
                    && n.NetworkInterfaceType != NetworkInterfaceType.Loopback
                    && n.NetworkInterfaceType != NetworkInterfaceType.Tunnel);

        private static long? PingMs(string host)
        {
            try
            {
                using var ping = new Ping();
                var r = ping.Send(host, 2000);
                return r.Status == IPStatus.Success ? r.RoundtripTime : null;
            }
            catch { return null; }
        }

        private static bool CheckDns(string host)
        {
            try { return Dns.GetHostEntry(host).AddressList.Length > 0; }
            catch { return false; }
        }

        private static void RunCmd(string args)
        {
            try
            {
                var psi = new ProcessStartInfo("cmd.exe", "/c " + args)
                { CreateNoWindow = true, UseShellExecute = false };
                using var p = Process.Start(psi);
                p?.WaitForExit(15000);
            }
            catch { }
        }

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Program());
        }
    }
}
