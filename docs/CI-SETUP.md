# Unity CI setup

The workflow uses GameCI with Unity `6000.0.60f1` and requires a Unity Personal license file.

## Create a license file for GameCI

1. Install and open Unity Hub, sign in with the Unity account that owns the project, and install Unity 6000.0.60f1.
2. Open the project once in the Editor and accept the Personal license terms.
3. In a terminal, activate a floating CI license with GameCI's activation image:

```bash
docker run --rm -it \
  -e UNITY_EMAIL=your-email \
  -e UNITY_PASSWORD=your-password \
  gameci/unity:ubuntu-6000.0.60f1-base \
  unity-editor -batchmode -quit -nographics -logFile - \
  -serial SB-XXXX-XXXX-XXXX-XXXX-XXXX \
  -username "$UNITY_EMAIL" -password "$UNITY_PASSWORD"
```

Copy the resulting Unity license file contents for the `UNITY_LICENSE` secret. Use a Unity Personal serial if Hub provides one; never commit the license or credentials.

## Add repository secrets

On GitHub open **Settings > Secrets and variables > Actions > New repository secret** and add:

- `UNITY_LICENSE`: the complete license file contents
- `UNITY_EMAIL`: the Unity account email
- `UNITY_PASSWORD`: the Unity account password

The workflow runs EditMode and PlayMode tests, a StandaloneWindows64 build, and the plain NUnit SaveSystem tests. CI execution itself must be verified on GitHub after these secrets are configured.
