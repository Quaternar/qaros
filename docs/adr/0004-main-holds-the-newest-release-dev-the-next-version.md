# ADR-0004: In qaros, main holds the newest release and dev the next version

- **Status:** accepted
- **Date:** 2026-12-10
- **Applies to:** this repository only. The product repository, its SDK and the app and plugin
  repositories keep the branches of [ADR-0001](0001-one-versioning-scheme.md) (the app
  repositories also [ADR-0002](0002-app-release-on-merge.md)).
- **Supersedes:** for this repository, the *Branches* section of
  [ADR-0001](0001-one-versioning-scheme.md). Its versions, tags and changelog rules stand.

## Context

- `main` of this repository is what users get: its `CHANGELOG.md` and `changelog/` are the public
  release notes, its `vX.Y.Z` tags are the releases, and the app repositories run this
  repository's release workflow from `main`.
- Under ADR-0001 `main` moved on to the next minor while the candidates of a release were tested
  on `release/X.Y`. The release tag was not on `main`'s history (0.10.0 needed `main` rebuilt to
  get it there), and the app repositories' release workflow followed unreleased work.

## Decision

| Branch | Holds | `VERSION` | Takes |
|---|---|---|---|
| `main` | the newest release and its preparation | that release's `X.Y.Z` | the release's candidates, fixes, docs corrections and release commits |
| `dev` | `main` plus the next version | the next minor `X.(Y+1).0` | everything for the next version, and every change of `main` |

```mermaid
gitGraph
    commit id: "v0.10.0"
    branch dev
    commit id: "0.11 work"
    checkout main
    commit id: "0.10 docs fix"
    checkout dev
    merge main id: "main into dev"
    commit id: "more 0.11 work"
    checkout main
    merge dev id: "0.11 preparation"
    commit id: "v0.11.0"
```

- **History is never rewritten.** Pull requests to `main` and `dev` are merged with a merge
  commit (or the branch is fast-forwarded); `main` and `dev` are never rebased or force-pushed, so
  open pull requests and the other branch keep building on them. History is not kept linear.
  Every `vX.Y.Z` tag stays on `main`'s history because `main` only moves forward.
- **The next version goes to `dev`.** Pull requests for the next version target `dev`; its
  `VERSION` names that version.
- **`dev` always contains `main`.** A fix of the released version goes to `main` first; then
  `main` is merged into `dev` with a merge commit.
- **The documentation site deploys from `dev`.** Because `dev` contains `main`, it holds every
  released version's frozen docs (the newest one is the site's default) and, as the working copy
  labelled `X.(Y+1) (dev)`, the next version's docs as they are written. A correction to a released
  version's docs changes its frozen copy under `docs/website/versioned_docs/` on `main`.
- **Preparing the next release:** with `main` merged into `dev`, merge `dev` into `main` (a
  fast-forward when `main` has nothing `dev` lacks, else a merge commit). From then on the candidates, their fixes and the release are made on `main`,
  and `dev` continues from `main` for the version after.
- **A patch release** of the newest version (`X.Y.(Z+1)`) is made on `main`. A `release/X.Y`
  branch is needed only to patch a version older than the one on `main`; ADR-0001's rule that
  only the newest release is supported keeps that rare.

## Consequences

- The site shows the newest release by default and the next version's docs at `/docs/dev/`, both
  current with every merge into `dev`.
- `main` is never deployed by itself: a change on `main` reaches the site when `main` is merged
  into `dev`.
- The app repositories' release workflow always comes from released code.
- The product repository's `main` pins this repository's `dev`; its release branch pins `main`.

## Alternatives

| Alternative | Why not |
|---|---|
| ADR-0001 branches (`main` next minor, `release/X.Y` fixes) | The tag is not on `main`, and the app workflows follow unreleased work |
| One `main`, releases tagged on it, no `dev` | The next version's work would wait unmerged while a release is tested |
| Deploy the site from `main` | The next version's docs could not be read until its release |
| Linear `main` (rebase merges) | `main` merged into `dev` and `dev` brought into `main` would need a rebased `dev` or a force push, which breaks every open pull request on `dev` |
