# ADR-0012: The native manifest follows the toolchain

- **Status:** proposed
- **Date:** 2026-12-14
- **Approved by:** pending
- **Amends:** ADR-0011, the last paragraph of Consequences
- **Follows:** ADR-0010, ADR-0011

## Context

The 1.0.0 release dry run (run 49140887789) built four natives whose hashes differ from
`native/CHECKSUMS.txt`, from unchanged sources and the unchanged tag `v4.0.0`:

| RID | committed | built | what moved |
| --- | --- | --- | --- |
| `osx-x64`, `osx-arm64` | `2a02b03e`, `fc56aaf7` | `59d57f8a`, `477a6a81` | `macos-14` was retired; the jobs now run on `macos-15`, with a newer Xcode |
| `win-x64`, `win-arm64` | `31f854b0`, `7a85fbee` | `bd4e717f`, `35804fdc` | `cl.exe` 19.44.35228 (ADR-0010) to 19.44.35230 on image `20261207.389` |

ADR-0011 said a Windows mismatch should go to `win-drift.yml` before anyone touches the manifest.
That was done (run 49139460792), and it shows a new compiler patch release, not the image-dependent
output that `/GL` caused. On that image, `reproducible.yml` builds each Windows RID twice in one job
and gets `bd4e717f` and `35804fdc` both times, which matches the dry run.

## Decision

A checksum mismatch is regenerated only when two things are both true:

1. A named toolchain component changed version. That means the compiler, linker or SDK for
   Windows, Xcode for macOS, or the compiler or container image digest for Linux.
2. `reproducible.yml` is green for that RID on the new toolchain.

The PR that regenerates the manifest cites both. Otherwise the mismatch is a real one, and the
release stops.

The manifest is refreshed from the release dry-run artifacts for this change, with the values in
the table above.

## Why

Hosted runner images update weekly, and a compiler patch release is expected to change code
generation. Requiring identical bytes across compiler versions would make every release depend on
whether an image rolled out in between. Pinning images was already rejected in #45.

The manifest still does its job. It proves that the shipped bytes are the bytes a reviewed,
reproducible build produced. The rule above is what keeps a refresh from becoming the autopilot
habit the runbook warns about: a refresh with no named version change is not allowed.

## Consequences

Expect a manifest refresh PR before most releases. The runbook's release checklist includes it.

`docs/benchmarks/1.0.0/` measured `osx-arm64`, `win-x64` and `win-arm64` binaries from earlier
toolchains, as `docs/performance.md` already says.
