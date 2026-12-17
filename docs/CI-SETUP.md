# Unity CI setup

GameCI's current v4 activation guide says Unity Personal uses a `.ulf` license file created locally in Unity Hub. It does not use a serial such as `SB-...`.

## Personal activation

1. Install Unity Hub and Unity `6000.0.60f1` locally.
2. Sign in with the Unity account used for CI.
3. In Unity Hub open **Preferences > Licenses**, click **Add**, and choose **Get a free personal license**. Complete the activation flow so Hub actually creates the file.
4. On Windows, copy the contents of `C:\ProgramData\Unity\Unity_lic.ulf`.
5. In GitHub open **Settings > Secrets and variables > Actions** and create:
   - `UNITY_LICENSE`: complete `.ulf` contents
   - `UNITY_EMAIL`: Unity account email
   - `UNITY_PASSWORD`: Unity account password

Do not add `UNITY_SERIAL` for a Personal seat. `UNITY_SERIAL` is for Plus/Pro licenses. GameCI's current documentation says the Test Runner and Builder actions perform activation using these secrets.

## Important limitation

GameCI documents `.ulf` activation for Personal, but Unity Hub UI and license availability can vary by account and version. If Hub does not offer the Personal **Add** flow or CI rejects the `.ulf`, this repository cannot guarantee a hosted Unity job for that account. In that case, keep the Unity-free `dotnet test` job enabled and run Unity EditMode/PlayMode tests and the Windows build locally in Unity 6000.0.60f1. Do not put credentials or license files in the repository.

## Workflow secrets

The workflow uses `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD` for both GameCI jobs. It does not require `UNITY_SERIAL` for Personal. GitHub Actions secrets are added at **Settings > Secrets and variables > Actions > New repository secret**.

References: [GameCI activation](https://game.ci/docs/github/activation/), [GameCI getting started](https://game.ci/docs/github/getting-started/), and [game-ci/unity-builder](https://github.com/game-ci/unity-builder).

## Enabling hosted Unity jobs

The Unity jobs are gated behind the repository variable `UNITY_CI_ENABLED`. Add it at **Settings > Secrets and variables > Actions > Variables** with the value `true` only after the license secrets are ready. Leave it unset (or set to any other value) to run the Unity-free NUnit job without red CI from unavailable Unity licensing.
