# Publication checklist

## Current policy

The owner authorized the first [10.0 Windows installer release](https://github.com/Teodorito1991/Suikoden-II-Reforged-Nightmare/releases/tag/v10.0.0) only. Keep the public source repository and the published installer separate. Future release work requires fresh approval. Keep the earlier private review draft unpublished. See [AGENTS.md](AGENTS.md).

1. Review the staged files, run `python tools/audit-publication.py` and keep private logs, personal files, native game assets, saves, binaries and S2Tower out of Git.
2. Record the build identity, settings and actual verification scope. Separate managed checks, native components, startup and player-earned outcomes.
3. Push completed changes and verify the exact commit on GitHub and in CI. Documentation updates do not need a gameplay version.
4. Preserve dependency notices and credits. Personal installation and source synchronization do not authorize a release.

<details>
<summary>Historical notes from earlier versions · superseded by the guidance above</summary>

The repository and packages are prepared for review, not approved for public
publication. Keep repository visibility PRIVATE and releases DRAFT until the
owner explicitly approves making them public/publishing.

Recommended first tag: **v1.12.2-beta.1**, on `beta/v1.12.2`, internal
**1.12.2-guild-ui.1**. Main retains latest **v1.13** source. Optional development
tag **v1.13.0-dev.1** must not be presented as gameplay-accepted.

## Before any upload

- Run `python tools/audit-publication.py` and inspect staged files/history.
- Include only the clean publication history, never push the original private
  development repository/history bundle with logs, saves or extracted material.
- Confirm MIT approval, retained third-party notices and original-game exclusions.
- Verify ZIP/DLL hashes and the documented debug-path-only privacy change. Never
  substitute a rebuild or transfer exact-hash proof without disclosure.
- Candidate A completed its isolated startup smoke; keep that separate from full
  quest proof. Any replacement DLL hash needs its own checks; B remains untested.
- Keep acceptance exact-build scoped; do not advertise playable war skirmishes/XP.
- Check installation, update/config preservation and rollback instructions.
- Keep missing genuine screenshot slots honest; no generated mockup as evidence.

## If repository creation/push access is unavailable

The connected GitHub profile can be authenticated without exposing repository-
creation or release-upload tools. Local Git credentials may be separate. Do not
extract tokens from another app or post credentials into issues/chat.

Using GitHub or an authenticated official GitHub CLI, create
`Suikoden-II-Reforged-Nightmare` as **private**, without an auto-generated README
or license; those are already in this clean repository. Then attach only this
repository to the new remote and push `main`, `beta/v1.12.2` and the reviewed tags.
Never use `git push --mirror` on the private development project.

Prepare a **draft pre-release** targeting the reviewed beta tag. Attach only the
clean installation ZIP and checksums, with notes stating unchanged internal version,
new public hash and original-to-public mapping. A private repo is still an upload;
keep proprietary/private content excluded even before public publication.

No public visibility change or release publication is authorised by these
preparation instructions. Ask for that final approval with concrete reviewed files.

## Current private staging

The owner authenticated GitHub CLI. The private repository was created and its
PRIVATE visibility/admin access verified. Candidate A's exact public DLL passed
the isolated startup smoke. Draft release, upload receipts and final remote
verification are listed in the handoff report; no public launch is approved.

</details>
