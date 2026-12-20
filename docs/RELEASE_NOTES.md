# G7 Pro Xbox Wireless v0.1.3-test.1 — Receiver diagnostics

Test prerelease for [issue #2 (1.52)](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/2) and [issue #3 (1.53)](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3).

**This does not enable experimental flashing of 1.52 or 1.53.** Their conversion remains blocked; only previously allowlisted 1.46/1.47 can use the existing conversion workflow. Restoration remains untested and unavailable.

- Reopen valid two-pass backups from newer header-compatible receivers without treating successful capture as an error.
- Copy a sanitized compatibility report. The optional root-table diagnostic reports only CRC-checked, bounded region offsets and lengths for recognized names; it never decodes or exports payloads. Unknown/ambiguous regions or unavailable metadata are reported as such.
- Verify backup integrity and independently enforce the original conversion allowlist at both launch checks.
- Additional synthetic offline regression tests; no physical 1.52/1.53 conversion or restoration has been verified.

**Test instructions:** Download the Windows x64 ZIP, extract, and use **Load verified backup…** with the manifest from your existing capture, or capture a new backup with the existing read-only backup workflow. Select **Copy compatibility report**, review it, and post the text to the relevant issue with controller model/firmware and OS. No firmware updater is needed to inspect an existing backup. Do not publish your dumps, manifest, IDs, hashes, keys, or private logs. See docs/RECEIVER-1.53.md.

The unsigned executable requires Windows 10/11 x64 and .NET Framework 4.8; hardware capture requires administrator access. Source and SHA-256 checksums are attached. No vendor firmware or personal dumps are bundled. v0.1.2 remains unchanged.
