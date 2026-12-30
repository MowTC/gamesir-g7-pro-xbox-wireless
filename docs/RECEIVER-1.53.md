# Stock receiver 1.53 investigation (issue #3)

Status: backup reported working; conversion and restoration **not verified**. This branch is read-only with respect to 1.53 flash; the conversion allowlist remains 1.46/1.47. No controller firmware change is required for diagnostics.

## Evidence so far

- [Issue #3](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3): Sunset Boulevard receiver identified as JS_3103_DG 1.53, BR23 UBOOT1.00, 512 KiB / JEDEC 856013. Reporter says both full reads match, the header is at 0x1000, and maximum flash range / filesystem / alignment fields match.
- [Issue #1](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/1): community hardware test of 1.47 → 5.12. Reported VM (settings) region at 0x7DF00 / 0x1000 before conversion vs 0x7CF00 / 0x2000 in 5.12; reported BTIF at 0x7EF00 in both. These are community observations, not independently confirmed and not assumed for 1.53.
- There is no 1.53 flash image in this repository; the reported structural comparison was performed independently by the volunteer testers. Header similarity and identical JEDEC ID are insufficient to establish internal compatibility. Version 1.52 is also unverified.

- [Jared’s test.1 report](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3#issuecomment-7886953902): on Windows 10 Pro x64, he successfully loaded his existing 1.53 backup with matching saved SHA-256; controller firmware 2.4.9. The root table could not be verified. That combined failure does not establish a layout change; the same parser has not been compared against a real 1.47 backup.

- [Jared’s test.2 report](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3#issuecomment-7888741235): all five documented fixed-format root headers pass CRC and terminate; the first (and last) failing relative range is entry 5, while absolute ranges fit. Plaintext fails at entry 1. This narrows the open question to the address/range interpretation, not a missing table. We do not yet know whether the same last-entry behavior occurs on 1.47 or what entry 5 denotes.

- [TeddyHu’s December 30 report](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3#issuecomment-8211590927) independently agrees with Jared's five-entry root table and reports VM, BTIF and PRCT reserved ranges matching the previously reported 1.47 VM/BTIF arrangement. Their local application-header encoding parameter differs from both variants of the official 5.12 UFW. The boot region reportedly matches 5.12, but that does not establish application compatibility.
- [Jared’s December 30 follow-up](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3#issuecomment-8218840902) confirms matching root geometry and volunteers for a local match/no-match test. No conversion was attempted by either tester.

## Collect read-only data

1. Download the Windows x64 diagnostics prerelease v0.1.3-test.4 from the [test release](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/releases/tag/v0.1.3-test.4), extract it and run the app. Do not use v0.1.2 for the new feature. The vendor updater is optional for the original root-only report; it is required for the new encoding comparison.
2. In the app, use **Load verified backup…** and select the existing backup's manifest.json. The app reopens both full dumps, checks their equality and stored SHA-256 locally, parses the header, and distinguishes verified backup from eligibility. No receiver connection is required to load an existing backup.
3. For the optional comparison, use **Select dongle updater…** and select the exact original GameSir Wuchang dongle 5.12 PID Protected EXE (not a prepared or controller updater). Do not connect a receiver or open the conversion updater. Click **Copy compatibility report**. Review the clipboard and share only that report, plus controller model/firmware, receiver firmware from USB descriptors if available, and OS. Do not share raw images, manifests, dump hashes, device IDs, logs containing paths or serials, credentials, or other device-specific material.
4. The report attempts a bounded, CRC-checked top-level JLFS table read and prints recognized region offsets and lengths (uboot.boot, app_dir_head, VM, BTIF), when verifiable. Test.3 also compares relative/absolute range candidates for recognized, terminal and range-failing entries, but only after the full documented table's CRCs and termination validate. Unknown names are redacted, geometry is omitted if neither candidate fits, and any overlap with the root header/table or final reserved tail is labeled. The public reserved marker is shown as set/clear, not raw flags. No addressing mode is asserted. "Not found at root" does not mean absent from the firmware. "Unavailable" means the metadata reader could not validate the table, not necessarily a corrupt backup or incompatible receiver. Test.2 separates the failure stage and includes the number of validated headers, first failed entry and fixed header address, and bounds/termination outcomes. If the documented format fails, it also checks an unmodified plaintext table hypothesis at the same starting point. Alternate observations are not compatibility evidence. The root probe does not search for device-specific keys; no raw bytes or CRC values are exported.
5. If you already have independently decoded the regions using your own tools, report only the named VM and BTIF region offsets and lengths (or unknown). Do not provide contents, keys, or identifiers, and do not infer offsets based on older versions. Test.4 separately checks whether a unique encoding parameter validates the fixed application directory header sequence; it does not decode firmware payload contents or establish which regions are preserved.

A matching report from an existing, privately retained 1.46 or 1.47 backup would provide a useful parser control; no new capture or conversion is required.

## Optional test.4 encoding comparison

The match-only diagnostic uses the documented JLFS/SFC header format (32-byte blocks; per-block encoding keyed relative to the verified application directory) and the official UFW header/list format from [jl-misctools](https://github.com/kagaimiq/jl-misctools/blob/7023e7572f2c6233c9c894b11e8ee2ac2936168b/firmware/fwunpack_newfw.py). It bounds the candidate comparison to one CRC-valid root directory and the CRC-valid terminated application header sequence containing reserved VM/BTIF/PRCT entries. It validates the original EXE, both pinned UFW payloads, their encoded descriptor lists and each of four flash segments, requiring consistent unique candidates within a variant. Flat and documented nested application header sequences are considered. It never exports candidate values, content, hashes, or identifying data. Nothing is written or uploaded by the comparison.

- **match** / **no match** is only reported when the receiver and that variant each have a uniquely verified candidate.
- **unavailable** does not mean mismatch. It indicates that the parser, integrity checks, uniqueness, supported structure or segment count did not validate. This is a first implementation against published format notes and synthetic fixtures, not verified real 1.53/UFW data.
- **not run** means no exact original updater was selected. The existing root report remains available.

A matched header encoding parameter is not an authentication-key comparison, proof that the boot ROM will accept a new image, proof of safe updating, or verification of pairing, audio or restoration. Do not flash a 1.52/1.53 receiver, even if the report says match.

## Before considering an experimental flash

- Compare verified non-sensitive 1.53 file/region metadata with the known 1.46/1.47 and 5.12 layouts, particularly the settings and reserved areas. Obtain comparable data locally from an owner who has a tested stock backup and the exact official 5.12 package; avoid distributing those files.
- Establish whether changes may affect pairing or boot, and investigate a repeatable restore/recovery procedure on lab or expendable hardware. The full SPI capture is not a proven recovery method and excludes OTP/eFuses and other chips.
- Retain exact firmware package validation, same-receiver replug checks, and the version-specific allowlist. Do not propose a general version override, erase-all, controller flash, or recovery guarantee.
- Consider a separately labeled experimental build only after the evidence and risks have been reviewed. Report PC input, Xbox input, pairing, and reconnection after power cycles if a future hardware test is undertaken.

The diagnostics feature neither changes the official updater nor writes flash for any unvalidated receiver. Issue #3 should remain open while research continues.
