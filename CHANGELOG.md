# Changelog

## 1.1.0 — 2026-12-01

### Added

- Saved RDP connections accessible from the system tray, with editable names,
  host addresses, ports and optional user names.
- User-defined connection groups displayed as tray submenus. Existing profiles
  remain ungrouped until assigned; moving profiles preserves their saved layouts.
- A visual monitor picker matching the current Windows desktop geometry, with
  selection of physical or virtual displays and the remote session primary.
- Independent layout suggestions for each connection and stable monitor set,
  retained across application restarts, unplug/reconnect and display renumbering.
- Atomic profile storage with backups and compatibility with earlier RDP catalogs.

### Reliability

- Resolve actual Remote Desktop Connection monitor IDs through native window text
  and accessibility, rather than assuming they match Windows display numbers.
- Keep the Windows monitor map visible when RDP monitor-ID discovery fails.
- Exclude the split physical source from remote-monitor and remote-primary
  selection using its stable identity; its virtual segments remain selectable.
- Validate adjacent monitor selection and recheck topology before client launch.
  Missing, overlapping, ambiguous or stale selections stop the operation.
- Delegate authentication to Windows Remote Desktop Connection without storing
  passwords in profiles or generated connection files.

### Validation

- Add automated coverage for profiles, groups, legacy catalogs, remembered
  monitor sets, launch preflight and modern monitor-list windows.
- Exercise the actual picker with controlled Windows fixtures for probe failure,
  portrait/negative-coordinate geometry and split-source exclusion.
- Preserve the existing monitor identity, installer and driver build checks.

The driver protocol and signing configuration are unchanged. Existing remote
sessions are not automatically rearranged when the local display topology changes.
