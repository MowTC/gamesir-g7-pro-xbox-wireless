# G7 Pro Xbox Wireless v0.1.3-test.3 — Root address comparison

Thanks to [jared-eng-ph](https://github.com/jared-eng-ph) for the [test.2 hardware-backup report](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3#issuecomment-7888741235). On 1.53, all five documented root-entry headers passed CRC and the table terminated. Only entry 5 failed relative bounds; absolute bounds fit. The plaintext hypothesis did not pass CRC.

**This does not establish the address convention or compatibility with Wuchang 5.12.** The new diagnostic does not enable flashing of 1.52/1.53. Restoration remains untested; previously supported 1.46/1.47 are unchanged.

- Compare candidate relative and absolute physical ranges for recognized, terminal, or range-failing entries after the full documented root table verifies.
- Redact unknown names and raw flags; report only public reserved-marker classification. Suppress numerical geometry when neither interpretation fits. Label overlap with root metadata or the reserved flash tail.
- Preserve all existing backup, vendor package, replug and conversion eligibility checks.
- Add offline synthetic regressions matching the *shape* of Jared's reported result, not his private dump. No hardware writes performed in tests.

**Testing:** Extract the Windows x64 ZIP and select **Load verified backup…** with your existing manifest, then **Copy compatibility report**. Share just the redacted text in [issue #3](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3) or [issue #2](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/2). A comparison report from an existing 1.46/1.47 stock backup would be especially useful. No new capture or vendor updater is required if a backup exists.

Please do not share firmware dumps, manifests, device identifiers, hashes, credentials, keys, raw header values or private logs. Nothing is uploaded automatically. Windows 10/11 x64 and .NET Framework 4.8; unsigned executable. Source and checksums attached; older release assets are unchanged.
