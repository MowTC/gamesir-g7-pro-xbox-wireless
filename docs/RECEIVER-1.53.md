# Stock receiver 1.53 investigation (issue #3)

Status: backup reported working; conversion and restoration **not verified**. This branch is read-only with respect to 1.53 flash; the conversion allowlist remains 1.46/1.47. No controller firmware change is required for diagnostics.

## Evidence so far

- [Issue #3](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3): Sunset Boulevard receiver identified as JS_3103_DG 1.53, BR23 UBOOT1.00, 512 KiB / JEDEC 856013. Reporter says both full reads match, the header is at 0x1000, and maximum flash range / filesystem / alignment fields match.
- [Issue #1](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/1): community hardware test of 1.47 → 5.12. Reported VM (settings) region at 0x7DF00 / 0x1000 before conversion vs 0x7CF00 / 0x2000 in 5.12; reported BTIF at 0x7EF00 in both. These are community observations, not independently confirmed and not assumed for 1.53.
- There is no 1.53 flash image or verified structural comparison available in this repository. Header similarity and identical JEDEC ID are insufficient to establish internal compatibility. Version 1.52 is also unverified.

- [Jared’s test.1 report](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3#issuecomment-7886953902): on Windows 10 Pro x64, he successfully loaded his existing 1.53 backup with matching saved SHA-256; controller firmware 2.4.9. The root table could not be verified. That combined failure does not establish a layout change; the same parser has not been compared against a real 1.47 backup.

- [Jared’s test.2 report](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/3#issuecomment-7888741235): all five documented fixed-format root headers pass CRC and terminate; the first (and last) failing relative range is entry 5, while absolute ranges fit. Plaintext fails at entry 1. This narrows the open question to the address/range interpretation, not a missing table. We do not yet know whether the same last-entry behavior occurs on 1.47 or what entry 5 denotes.

## Collect read-only data

1. Download the Windows x64 diagnostics prerelease v0.1.3-test.3 from the [test release](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/releases/tag/v0.1.3-test.3), extract it and run the app. Do not use v0.1.2 for the new feature. No vendor updater is needed to load or inspect an existing backup.
2. In the app, use **Load verified backup…** and select the existing backup's manifest.json. The app reopens both full dumps, checks their equality and stored SHA-256 locally, parses the header, and distinguishes verified backup from eligibility. No receiver connection is required to load an existing backup.
3. Click **Copy compatibility report**. Review the clipboard and share only that report, plus controller model/firmware, receiver firmware from USB descriptors if available, and OS. Do not share raw images, manifests, dump hashes, device IDs, logs containing paths or serials, credentials, or other device-specific material.
4. The report attempts a bounded, CRC-checked top-level JLFS table read and prints recognized region offsets and lengths (uboot.boot, app_dir_head, VM, BTIF), when verifiable. Test.3 also compares relative/absolute range candidates for recognized, terminal and range-failing entries, but only after the full documented table's CRCs and termination validate. Unknown names are redacted, geometry is omitted if neither candidate fits, and any overlap with the root header/table or final reserved tail is labeled. The public reserved marker is shown as set/clear, not raw flags. No addressing mode is asserted. "Not found at root" does not mean absent from the firmware. "Unavailable" means the metadata reader could not validate the table, not necessarily a corrupt backup or incompatible receiver. Test.2 separates the failure stage and includes the number of validated headers, first failed entry and fixed header address, and bounds/termination outcomes. If the documented format fails, it also checks an unmodified plaintext table hypothesis at the same starting point. Alternate observations are not compatibility evidence. No search for device-specific keys is performed; no raw bytes or CRC values are exported.
5. If you already have independently decoded the regions using your own tools, report only the named VM and BTIF region offsets and lengths (or unknown). Do not provide contents, keys, or identifiers, and do not infer offsets based on older versions. The app's report does not decode the nested application file table or establish which regions are preserved.

A matching report from an existing, privately retained 1.46 or 1.47 backup would provide a useful parser control; no new capture or conversion is required.

## Before considering an experimental flash

- Compare verified non-sensitive 1.53 file/region metadata with the known 1.46/1.47 and 5.12 layouts, particularly the settings and reserved areas. Obtain comparable data locally from an owner who has a tested stock backup and the exact official 5.12 package; avoid distributing those files.
- Establish whether changes may affect pairing or boot, and investigate a repeatable restore/recovery procedure on lab or expendable hardware. The full SPI capture is not a proven recovery method and excludes OTP/eFuses and other chips.
- Retain exact firmware package validation, same-receiver replug checks, and the version-specific allowlist. Do not propose a general version override, erase-all, controller flash, or recovery guarantee.
- Consider a separately labeled experimental build only after the evidence and risks have been reviewed. Report PC input, Xbox input, pairing, and reconnection after power cycles if a future hardware test is undertaken.

The diagnostics feature neither changes the official updater nor writes flash for any unvalidated receiver. Issue #3 should remain open while research continues.
