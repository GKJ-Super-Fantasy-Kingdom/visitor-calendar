# Current release

- Status — Public release verified.
- Package — `VisitorCalendar 0.1.6`
- Game — Super Fantasy Kingdom `0.8.070`
- ZIP filename — `VisitorCalendar-0.1.6.zip`
- Release ZIP SHA-256 — `8ed434e36220cd040c1614a8fac48c6f378ac44e10a5f20c0c1760e85e6aaecb`
- DLL SHA-256 — `1ed46de8ef84e5d9d03bb8ee29010b9a64f3bd8b282c3fe89bdfbf7f44efa35a`
- Verified on — 2026-11-29

## Build and package inputs

- C# project and checks. [VisitorCalendar.csproj](../../VisitorCalendar.csproj) · [tests](../../tests)
- Package manifest, icon, and recipe. [thunderstore/manifest.json](../../thunderstore/manifest.json) · [thunderstore/icon.png](../../thunderstore/icon.png) · [package.py](../../package.py)
- Packaged README source. [thunderstore/README.md](../../thunderstore/README.md)
- Approved screenshots. [docs/screenshots](../../docs/screenshots)
- Working source license. [LICENSE](../../LICENSE)
- The tested DLL was built from the 0.1.6 source changes on base commit `95499ca45085f78c40905b4cb90b71c91b64289c`. The same gameplay source accompanies this record.

## Verification

- The Release build passed config, schedule, and compatibility checks against 0.8.070, including 26 Harmony hook signatures and 7,424 companion schedule comparisons.
- The player signed off on this DLL in Test - Mods. The tested ZIP SHA-256 is `108931d782d160896a2ea5def9da30e6d4d1b5be6a9a4032f9e5c186a223d6f9`. The release repack changes only the root player guide. The verifier checked all six members, including the same tested DLL, manifest, icon, license, and changelog.
- The approved [Human 1×](../screenshots/current/human-calendar-1x.png) and [Undead 1.5×](../screenshots/current/undead-calendar-1p5x.png) images were captured with 0.1.3. They show the appointment layout retained at the 0.1.6 defaults. The new display options have no exact-build approved captures.

## Public readback

- Verified `GKJ-VisitorCalendar 0.1.6` in **Super Fantasy Kingdom → Mods** on 2026-11-29 at 23:45 PHT. [Thunderstore listing](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/VisitorCalendar/) · [Exact download](https://thunderstore.io/package/download/GKJ/VisitorCalendar/0.1.6/)
- The public ZIP matches the verified release ZIP byte for byte. The packaged DLL and public icon also match their verified bytes. Both pinned images loaded in Details at 1920 × 1080, and the compatibility and dependency destinations resolved.
- Source release commit `aba68b4c341c5e21b424aeb4f1ff9c0292dbe6fa`. [Source tag `v0.1.6`](https://github.com/GKJ-Super-Fantasy-Kingdom/visitor-calendar/tree/v0.1.6)

## Previous public release

- Verified public version `0.1.4` in Super Fantasy Kingdom → Mods. [Thunderstore listing](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/VisitorCalendar/)
- Source tag `v0.1.4` at `ae8d6b580ce9119599fe4e64a23acc61117f580f`. [GitHub tag](https://github.com/GKJ-Super-Fantasy-Kingdom/visitor-calendar/tree/v0.1.4)
- Exact public ZIP SHA-256 `2417257700c249b3c35e9a0c9b82f113e2c675603f445111afa2ede4009fb6ab`.
- Packaged DLL SHA-256 `3d751f5bf26fb783382fc0134b8621bbb245c082375a9eb82c55354ff13e6c3f`.
- An isolated source rebuild matched the public DLL after normalizing build metadata. The ZIP hash identifies the distributed archive.
