# Code signing policy

Free code signing provided by SignPath.io, certificate by SignPath Foundation.

## Scope

This policy applies to the Windows binaries and installer built from this repository:

- `PainelPizzaPrintAgent.exe`;
- `PainelPizzaPrintAgent.dll` (when included);
- `Setup_PainelPizzaPrintAgent.exe`.

## Build and signing process

1. Releases are built by GitHub Actions on GitHub-hosted Windows runners.
2. The unsigned agent artifact is uploaded to GitHub Actions.
3. SignPath signs the agent's PE files with the SignPath Foundation certificate.
4. Inno Setup builds the installer using the signed agent files.
5. SignPath signs the installer.
6. The signed files and SHA-256 hashes are published in the GitHub Release.
7. Every signing request is reviewed and approved by a project maintainer.

The private key is held in SignPath's HSM and is never distributed in this repository or in the release artifacts.

## Verification

Users can verify the signature with:

```powershell
Get-AuthenticodeSignature .\PainelPizzaPrintAgent.exe
Get-AuthenticodeSignature .\Setup_PainelPizzaPrintAgent.exe
```

The expected signer is **SignPath Foundation**.

## People and roles

- Project maintainer: publishes releases and reviews signing requests.
- SignPath approver: approves signing requests for releases.
- Contributors: submit changes through pull requests. Changes are reviewed before release.

Only builds produced from the public source code in this repository are signed. Binaries containing proprietary or non-open-source code are outside this policy.
