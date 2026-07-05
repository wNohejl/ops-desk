# Ops Desk

A native **WPF/XAML** desktop command center for a local agentic OS. Binds the OS dashboard API (localhost:5099) into a dark, data-bound desktop surface:

- **Claude usage** — output/input/cache tokens and message counts for the current 5-hour window, with estimated reset time (30s auto-refresh via `DispatcherTimer`)
- **Pipeline stats** — tracked job applications, inbox count, latest portfolio snapshot
- **Automations** — one button per token-free PowerShell script; runs it through the API and streams output into the window

Built to demonstrate WPF fundamentals in a real, daily-used tool: XAML resource styles, `DataTemplate` + `ItemsControl` binding, `DispatcherTimer` UI updates, async `HttpClient` + `System.Text.Json` without blocking the UI thread.

## Run

```bash
# prerequisite: the OS dashboard serving localhost:5099 (degrades gracefully if offline)
dotnet run --project src/OpsDesk
```

Roadmap: [PHASES.md](PHASES.md) — MVVM refactor, live charts, tray mode.

## License

MIT
