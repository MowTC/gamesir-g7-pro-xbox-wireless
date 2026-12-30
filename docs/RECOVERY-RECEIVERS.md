# Recovery, replacement receiver, and headset research — issue #5

[Community request](https://github.com/MowTC/gamesir-g7-pro-xbox-wireless/issues/5). None of these investigatory features is a supported recovery or cross-model flashing procedure.

## What is known

- A standard receiver on 1.46 and one on 1.47 were converted to 5.12 and confirmed for wireless controller input. Neither report establishes game audio, party chat, microphone, or long-term behavior.
- The two matching full SPI reads include the reserved flash tail but exclude eFuses/OTP and other chips. No raw write or restore has been implemented or verified. A full dump is not a guarantee of unbricking or a transferable receiver image. Do not publish it or clone another device's provisioning/pairing data.
- GameSir's [official G7 Pro FAQ](https://gamesir.com/support/manuals/gamesir-g7-pro) says it does not sell standalone replacement receivers and excludes the G7 Pro from its general-purpose accessory dongle compatibility list.
- The [September 2026 radio test report YCT2026SZ0727963E](https://device.report/m/d1a4260e7115551bda670b1f9c00e7dc79b685a6e57ea8fdd68eb33b5dda7292), section 2.2, identifies the G7 Pro and T7 Pro dongles as identical in electrical, hardware, software-parameter and mechanical design for the tested models, hardware V1.1/software V1.0. That is a promising lead for those models, not proof of interchangeable retail firmware revisions, console authentication or G7 Pro pairing.

## Request for hardware reports (no modifications needed)

- G7 Pro or T7 Pro receiver: exact model/revision or retail colour, reported normal-mode USB VID/PID and bcdDevice, Windows OS and controller firmware; omit serials/USB paths. For a G7 Pro, if already backed up, share a sanitized compatibility report. Do not try to force a T7 Pro through conversion.
- If a matching T7 Pro receiver becomes available, characterize it read-only first: model/revision, USB enumeration, update mode identity and flash layout where supported. Investigate stock pairing through normal documented controls without changing firmware; stop if unsupported. Compare only non-sensitive metadata.
- For an already converted receiver, test a known-good CTIA headset plugged into the unchanged controller while the controller is wireless on Xbox, with its USB cable disconnected. Check game sound, party chat incoming audio, whether a party member can hear the microphone, mute, volume and reconnection after controller/console power cycles. Report each separately as pass/fail/not tested along with Xbox model and firmware versions. Test the headset in a known-good wired setup as a control if needed.

## Recovery research milestones

1. Preserve verified pre-conversion backups in a separate private location along with receiver identity, firmware version, official updater and local logs. Make sure two images match and manifest reload succeeds.
2. Establish whether the ROM/update path remains available after an interrupted/failed update on expendable lab hardware; do not deliberately interrupt updates on a user's working receiver.
3. Establish the complete storage map, chip-specific configuration and intended recovery transport. Consider a hardware programmer only after identifying the actual chip, voltage, PCB and safe isolation requirements. No equipment or a method has yet been validated.
4. Require readback verification and actual functional restoration (original version, controller pairing, reconnect behavior) on lab hardware before implementing or advertising a restore workflow.
5. Research a commercially available spare only after verifying hardware and its own intact provisioning. Never clone private keys or MAC/pairing data from another receiver.

If a flash fails, stop repeated attempts, keep backups and logs private, and record the exact error and whether normal/update-mode USB enumeration is available. Do not enable whole-chip erase or rewrite authentication data. Users whose headset functionality is essential should wait for audio validation before converting, and should not convert every device based on one input-only test.
