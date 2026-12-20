# G7 Pro Xbox Wireless v0.1.3-test.2 — Receiver diagnostic follow-up

Thank you to [jared-eng-ph](https://github.com/jared-eng-ph) for confirming that test.1 successfully verifies and reopens a real receiver firmware 1.53 backup. The optional root-table reader returned an undifferentiated failure. This does not prove a changed firmware layout.

**Test.2 remains read-only for 1.52 and 1.53.** Their conversion is still blocked. Only previously allowlisted 1.46/1.47 can use the existing conversion workflow; recovery remains untested.

- Report exact diagnostic stage and count of CRC-verified headers, with the first failed entry/fixed header address, not raw bytes or CRC values.
- Distinguish relative bounds and absolute-offset hypothesis without treating it as confirmed. Test a plaintext hypothesis at the same fixed table starting point if the documented format fails. Candidate metadata is labeled unconfirmed; no nested payload or device-specific key extraction.
- Additional offline regression tests for CRC, bounds, blank blocks, incomplete tables and alternate-format redaction. No hardware conversion is performed by these tests.

**Testing:** Download the Windows x64 ZIP and use **Load verified backup…** with the existing manifest, then **Copy compatibility report**. No receiver connection or vendor updater is required for this saved-backup inspection. Post the text in [issue #3](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3) (1.53) or [issue #2](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/2) (1.52). A report from a previously working 1.46/1.47 backup would also help validate the parser against a control.

Do not share your own dump, manifest, per-device hashes, IDs, raw CRC values, keys or private logs. No data is uploaded automatically. Windows 10/11 x64 with .NET Framework 4.8; unsigned executable. Backup capture (if needed) requires administrator access. Source and checksums attached. v0.1.2 and test.1 remain unchanged.
