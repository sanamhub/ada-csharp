# Release runbook

## Before tagging

1. `CHANGELOG.md` has an entry for the version, moved out of Unreleased. The GitHub release
   notes are built from that section, so it is the text people will actually read.
2. `src/Ada.Url/Ada.Url.csproj` has the matching `<Version>`.
3. `native/CHECKSUMS.txt` matches the natives the release will build. It is produced by the
   `manifest` job in `native.yml`. If the upstream Ada tag or a build script changed, regenerate
   and commit it, or the release fails verification, which is the intended behaviour.

   To regenerate: run the `native` workflow, open the `manifest` job, and copy its combined
   output. Only change this file for a reason you can name. It exists so a binary that changed
   without one stops the release, and every builds-are-not-reproducible workaround ends with
   somebody regenerating it on autopilot, which is exactly the habit an attacker relies on.

   Every RID is reproducible: the same source and flags give byte identical output. Windows needs
   `/Brepro` and `/PDBALTPATH`, since MSVC otherwise stamps the build time and a fresh PDB
   signature into every binary, and it needs `/GL` off, since whole program optimisation makes
   the output track the runner image. See ADR-0010 and ADR-0011. The `reproducible build` workflow
   checks four RIDs weekly by building each twice in one job, as a sample. It cannot see drift
   across runner images; `win-drift.yml` can.

   If a checksum fails, treat it as a real mismatch until shown otherwise. Regenerate only when a
   named toolchain version moved and `reproducible.yml` is green for that RID on the new toolchain,
   and cite both in the PR (ADR-0012). For a Windows RID, `win-drift.yml` prints the `cl.exe` and
   `link.exe` versions. If nothing in the toolchain moved, the release stops.
4. `PublicAPI.Unshipped.txt` entries are moved to `PublicAPI.Shipped.txt` for a stable release.
5. CI is green on `main`.
6. `native/ADA_TAG` is the tag you mean to ship. Moving it is a deliberate change gated by the
   conformance suite (ADR-0003), never a side effect of a release.

The first two are checked by the `preflight` job before anything is built, so getting one wrong
costs seconds rather than a whole release. The manifest is checked against the natives this run
built, in the `checksums` job, before the approval gate.

## Releasing

```bash
git tag v0.1.0
git push origin v0.1.0
```

That triggers `release.yml`:

| Job | What it does |
| --- | --- |
| `preflight` | Checks the tag, the project version and the changelog agree. Seconds. |
| `natives` | Builds all eight native libraries from the pinned upstream Ada tag. |
| `verify` | Packs with the completeness gate active and consumes the package from a clean project on five platforms, Alpine included. |
| `checksums` | Compares the natives this run built against `native/CHECKSUMS.txt`, before anyone is asked to approve. |
| `publish` | Waits on the `production` environment approval, then packs, builds the SBOM, pushes to nuget.org, and creates the GitHub release. A dry run skips the approval and the push. |
| `verify published` | Called by `release.yml` after `publish`. Waits for nuget.org validation, then installs the package from the live feed on five platforms. |

Approve the deployment at the run's page, under `publish`, `Review deployments`.

Everything after the approval is automatic. **The GitHub release is created by the workflow**,
with notes taken from the `CHANGELOG.md` section for the tag, an install snippet, and the
`.nupkg`, `.snupkg` and SBOM attached. A tag containing a `-`, so any beta or rc, is marked as a
prerelease. Do not create one by hand at `/releases/new`; that only produces a duplicate.

Use the `workflow_dispatch` trigger with `dry-run: true` to exercise everything except the push
to nuget.org and the release creation.

## Rolling back

**A published NuGet package cannot be deleted.** Unlisting is the rollback, and it is the only
one available.

```bash
dotnet nuget delete Ada.Url <version> --source https://api.nuget.org/v3/index.json --non-interactive
```

Despite the command name that unlists rather than deletes. The package stays resolvable for
anyone who already depends on that exact version, and stops appearing in search and in version
ranges. Follow it with a patch release, because unlisting alone leaves existing consumers on the
bad version.

## After releasing

1. Read the release page. Confirm the notes match the changelog and that the nupkg, snupkg and
   SBOM are attached.
2. Watch `verify published`. It runs after `publish` and installs the package from nuget.org on
   Linux x64, Linux arm64, Alpine, macOS arm64 and Windows.

   It is called by `release.yml`, not triggered by the release event. A release created by a
   workflow using `GITHUB_TOKEN` does not start new workflow runs, so an `on: release` trigger
   here looks correct and never fires.

   Expect it to sit waiting. nuget.org validates and indexes a new package before anything can
   restore it, and documents that as taking up to an hour, so a package that is live on the site
   is not yet installable. The workflow waits up to 75 minutes. The release itself is created
   straight after the push and does not wait for any of this.
3. Open the next `Unreleased` section in `CHANGELOG.md` and bump `<Version>` for the next cycle.
   This is the one manual changelog step; nothing writes it for you.

## One time setup on nuget.org

Publishing uses trusted publishing, so there is no long lived API key anywhere. nuget.org
validates a short lived GitHub OIDC token against a policy and hands back a temporary key that
lives for one hour.

Register the policy once, at nuget.org under your username, Trusted Publishing:

| Field | Value |
| --- | --- |
| Repository Owner | `sanamhub` |
| Repository | `ada-csharp` |
| Workflow File | `release.yml` (file name only, no path) |
| Environment | `production` |

Then add one repository secret, `NUGET_USER`, holding the nuget.org **profile name**, not the
email address. That is all the workflow needs.

Two things to know about the policy. It applies to every package owned by the chosen owner, so
pick between your user and an organisation deliberately. And on a private repository a new policy
is only temporarily active for seven days until the first successful publish records the
repository and owner IDs, which is what stops someone deleting a repository, recreating it under
the same name, and publishing as if nothing changed. This repository is public, so that does not
apply here.

If trusted publishing is not yet visible on the account, it is being rolled out gradually. The
fallback is a scoped API key in a `NUGET_API_KEY` secret, which then has to be rotated and is
worth replacing with trusted publishing when it appears.

## What is not automated yet

Code signing is gated behind the `CODE_SIGNING_ENABLED` repository variable and needs a
certificate in the `production` environment. Until one exists the step is skipped rather than
faked. macOS notarisation has the same status, gated on `MACOS_SIGNING_IDENTITY`.
