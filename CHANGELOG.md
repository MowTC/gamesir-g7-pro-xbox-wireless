# Changelog

## 0.1.3-test.4 — local application encoding comparison

- Two independent 1.53 root-table reports agree. TeddyHu also reports a different application-header encoding key from both official 5.12 variants; this is an unreplicated observation, not proof of an incompatible receiver.
- Optional read-only comparison with the locally supplied exact official updater: validate its integrity records, container and both pinned UFW images; require a unique CRC-checked application-table candidate and four consistent, CRC-checked flash segments for each variant. Report match, no match, or unavailable without exporting keys, payload bytes, or device data. The codec and packaging hypotheses are synthetic-tested, not yet hardware validated.
- Preserve all conversion allowlist and replug checks, existing releases and backup-only transport. No 1.52/1.53 flashing or restoration.
- Document the new recovery, replacement receiver and headset research track (issue #5).

## 0.1.3-test.3 — receiver address comparison

- Jared's test.2 report confirms five CRC-valid root entries and termination on a real 1.53 backup; only the last entry fails relative bounds, while absolute bounds fit.
- Show unconfirmed relative/absolute range candidates for recognized, terminal, and range-failing entries only after the full documented root table validates. Redact unknown names, withhold unbounded values, and flag root-header overlap and reserved-tail intersection.
- Keep diagnostic output independent from the 1.46/1.47-only conversion authorization. This does not validate 1.52/1.53 conversion.

## 0.1.3-test.2 — diagnostic follow-up

- Based on Jared's verified 1.53 backup report, distinguish first-entry blank/CRC failure, bounds failure and missing termination; include only the entry index and fixed header address, not CRC values or contents.
- Check the documented fixed header format and an explicitly unconfirmed plaintext hypothesis only at the fixed table start. Test absolute versus relative range validity without asserting an alternate addressing mode.
- Retain the original conversion allowlist and no restore operation; no hardware compatibility claim follows from the new diagnostics.

## 0.1.3-test.1 — receiver compatibility diagnostics prerelease

- Verify and reopen matching backups from header-compatible receivers independently of conversion eligibility, including 1.53 (issue #3) and 1.52 (issue #2).
- Add a manually copied, sanitized compatibility report. Inspect only recognized top-level JLFS metadata when the bounded table verifies; never decode or export contents. No automatic uploads or raw dump data.
- Retain the existing 1.46/1.47 allowlist at the UI and final launch checks; no new firmware writes or restoration support.
- Expand offline regression checks for unsupported versions, wrong product/header offset, integrity failures, and report redaction.

## 0.1.2 — community preview — 2026-11-24

- Accept standard `JS_3103_DG` receiver firmware **1.47**, alongside **1.46**. Other stock versions remain blocked.
- Credit **[baptisteba](https://github.com/baptisteba)** for the detailed [1.47 → Wuchang 5.12 hardware report on Xbox Series X](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/1), including controller/console power-cycle reconnection without changing controller firmware.
- Add four regression checks: accept 1.47, reject untested 1.53, reject a different product on 1.47, and resume a verified two-pass 1.47 backup. The offline suite now has 44 checks.
- Update the app's compatibility notice, documentation, version numbers, and release download links. Existing backup, flash-layout, product, package-hash, and replug checks remain in place.

## 0.1.1 — community preview

- Keep Restart as administrator available after loading a saved backup. Restarting requires selecting the firmware and loading the backup again; no partial conversion state is carried across processes.

## 0.1.0 — community preview

- Separate Windows app for the tested standard G7 Pro receiver 1.46 to Wuchang dongle 5.12 conversion.
- Exact official-package fingerprinting and unchanged UFW payload validation.
- Restricted receiver discovery and two-pass full SPI NOR backup, including reserved tail.
- Replug and durable-backup checks before opening a locally prepared vendor updater.
- No bundled GameSir firmware, private dumps, telemetry, controller update, or restore operation.
- Forty offline checks, plus optional integration checks against a user-supplied official updater.

The underlying method was verified for wireless input on one Xbox Series S setup. End-to-end conversion through the new app interface has not yet been repeated on stock hardware; broader compatibility is unverified.
