# Applying for SignPath Foundation

This repository contains only the open-source Windows print agent. The print-queue backend and web panel stay outside this project.

## Before applying

1. Keep the public GitHub repository named `local-print-agent`.
2. Push the generic source to `main`.
3. Confirm the license is an OSI license. This repository uses MIT.
4. Keep a public release available, for example `v1.3.2`.
5. Make sure the README explains what the agent does, the API contract and how to build it.
6. Keep `CODE_SIGNING_POLICY.md` linked from the README.
7. Do not include application secrets, private keys, `.env`, backend code or proprietary libraries.

## GitHub repository settings

- Enable branch protection for `main` before the first signed release.
- Require pull requests for changes.
- Enable MFA for maintainers.
- Restrict who can approve releases.
- Install the SignPath GitHub App when requested during onboarding.

## SignPath application

Apply at <https://signpath.org/apply> and provide:

- public repository URL;
- MIT license;
- project description;
- download page/README;
- code signing policy;
- maintainer and approver roles;
- privacy policy;
- explanation that the agent is a generic ESC/POS client that sends print jobs to a configured API and local printer using a per-device token.

## After approval

In the SignPath project, create two artifact configurations using the XML files in `signpath/`:

| Slug | File |
|---|---|
| `agent` | `signpath/agent-artifact.xml` |
| `installer` | `signpath/installer-artifact.xml` |

Create a signing policy that requires manual approval for each release.

Configure these GitHub repository variables:

```text
SIGNPATH_ENABLED=true
SIGNPATH_ORGANIZATION_ID=<SignPath organization id>
SIGNPATH_PROJECT_SLUG=<SignPath project slug>
SIGNPATH_SIGNING_POLICY_SLUG=<SignPath signing policy slug>
SIGNPATH_AGENT_ARTIFACT_CONFIG_SLUG=agent
SIGNPATH_INSTALLER_ARTIFACT_CONFIG_SLUG=installer
```

Configure this GitHub repository secret:

```text
SIGNPATH_API_TOKEN=<token for a SignPath user with submitter permission>
```

Then push a tag:

```powershell
git tag v1.3.1
git push origin v1.3.1
```

The workflow builds the agent, signs it, builds the Inno Setup installer from the signed agent, signs the installer, and publishes both hashes in the GitHub Release.

## Verification

```powershell
Get-AuthenticodeSignature .\LocalPrintAgent.exe
Get-AuthenticodeSignature .\Setup_LocalPrintAgent.exe
```

Expected signer: `SignPath Foundation`.

The certificate is issued to SignPath Foundation, not to a commercial vendor. If the release needs to show your company as publisher, a paid OV/EV certificate is required.
