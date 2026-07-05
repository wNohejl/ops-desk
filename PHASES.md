# Ops Desk — Phases

Target theme: WPF/XAML desktop engineering (data binding, styles, async UI).
Cap: 6–8 h/week. Each phase exits with something demonstrable.

## Phase 0 — Working window (done 2026-07-04)
- [x] WPF window: XAML resource styles (dark theme), panel layout
- [x] Claude usage panel bound to `/api/usage` (5h window, reset estimate)
- [x] Pipeline stats from `/api/state`; graceful offline degradation
- [x] Automations: `ItemsControl` + `DataTemplate` buttons → `/api/run/<script>` with output polling
- [x] `DispatcherTimer` 30s refresh; async HttpClient off the UI thread
- *Exit:* window runs against the live dashboard, buttons execute scripts. ✅

## Phase 1 — MVVM (~1–2 weeks)
- [ ] Refactor to MVVM: ViewModels + `INotifyPropertyChanged`, commands (`ICommand`), zero code-behind logic
- [ ] Unit tests for ViewModels (no UI needed)
- *Exit:* same window, testable ViewModels. **Learning:** the WPF pattern interviews ask about.

## Phase 2 — Visualization (~2 weeks)
- [ ] Token-burn sparkline over the window (custom `DrawingContext` or `Polyline` binding)
- [ ] Career pipeline `DataGrid` with stage coloring
- *Exit:* usage trend visible at a glance. **Learning:** WPF rendering + templating depth.

## Phase 3 — Desktop polish (~1 week)
- [ ] System-tray mode with usage in the tooltip, toast on automation completion
- [ ] Publish as single-file exe
- *Exit:* runs at login, lives in the tray. **Learning:** Windows desktop app lifecycle.

## Postings this evidences
- L3Harris Specialist SWE (WPF/XAML preferred, C#, multithreaded/async) — vault `Career/jobs/l3harris-specialist-swe.md`
- Any C#/desktop or mixed desktop+backend posting.
