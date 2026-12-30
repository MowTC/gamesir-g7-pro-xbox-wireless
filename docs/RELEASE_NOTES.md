# G7 Pro Xbox Wireless v0.1.3-test.4 — Local application encoding comparison

Thanks to [TeddyHu](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3#issuecomment-8211590927) and [jared-eng-ph](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3#issuecomment-8218840902) for two agreeing 1.53 root-table reports. Teddy reports that the application-header encoding parameter differs from both official 5.12 variants. This finding needs replication.

**Read-only diagnostics for 1.52/1.53, not a conversion release.** These versions remain blocked no matter what the report says. No restore feature is included; previously supported 1.46/1.47 and the stable preview are unchanged.

- Load a verified backup and optionally choose the exact original official Wuchang dongle 5.12 PID Protected EXE. Copy a local report showing only match, no match or unavailable for each variant. No updater is launched, no hardware writes or uploads are performed, and no key values or payload data are exported.
- Require a uniquely CRC-verified terminated application table, validated UFW metadata and four agreeing flash segments per variant. Incomplete or ambiguous data is **unavailable**, never a mismatch. This is a first implementation using the published format and synthetic tests, with real-package and receiver testing still needed.
- Retain root metadata diagnostics, two-pass verification, explicit version allowlist and launch checks. No raw backup restoration, replacement hardware support or headset promises.

**Testing:** Open the app, use **Load verified backup…** with the old manifest, choose **Select dongle updater…** with the original official 5.12 dongle EXE, then **Copy compatibility report**. No receiver connection or new capture is needed for an existing backup. Share only the redacted report in [issue #3](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3) or [issue #2](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/2). An original 1.46/1.47 backup would help as a positive control. Do not upload dumps, manifests, keys, personal identifiers, or vendor firmware.

Windows 10/11 x64 and .NET Framework 4.8; unsigned executable. Source and checksums attached. See [recovery and replacement receiver research](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/blob/research/receiver-1.53-diagnostics/docs/RECOVERY-RECEIVERS.md).
