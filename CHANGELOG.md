# QAROS Changelog

Everything that changes what QAROS users build against or see: the C API and C# API (SDK), the
Unity packages, the visualizer, what the mixer renders, the device apps, and changed assumptions
such as coordinate systems, units, colours and defaults. Each entry names the surface it
applies to. **Breaking** lists what needs action on your side when updating.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). In 0.x a minor version is a feature
upgrade that tries hard not to break you; when it must, the change is under **Breaking** with the
step to take. Only the latest version is supported.

This file is the short version, for reading: per release its highlights, what needs action when
you update (**Breaking**), **Security**, then what was added, changed and fixed, grouped by area.
The same text is the release's tag, its GitHub release, the release notes page of the
documentation and the `CHANGELOG.md` in every package. Every change in full, with its migration
steps, is in the version's file under [`changelog/`](changelog/), linked from each section.

The files under `changelog/` are generated for every release candidate and release. Only `Docs`
entries (changes to this repository's documentation) are written by hand, under `Unreleased` in
`changelog/unreleased.md`. The short text of a release is written by hand when it is released.

## [Unreleased]

Every change in full: [changelog/unreleased.md](changelog/unreleased.md)

## [0.9.0] - 2026-10-12

Every change in full: [changelog/0.9.0.md](changelog/0.9.0.md)

[Unreleased]: https://github.com/Quaternar/qaros/compare/v0.9.0...HEAD
[0.9.0]: https://github.com/Quaternar/qaros/releases/tag/v0.9.0
