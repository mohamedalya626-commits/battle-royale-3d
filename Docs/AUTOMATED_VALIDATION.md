# Automated Unity Validation

This repository includes a GitHub Actions workflow using GameCI to open the project in Unity 2022.3.8f1, compile scripts, and run EditMode smoke tests.

## One-time setup (Unity Personal)

The workflow needs a Unity Personal license. It does not need your Unity password in the repository.

1. On a computer with Unity Hub, sign in to the Unity account that owns the Personal license.
2. In Unity Hub open Preferences/Settings > Licenses and activate **Get a free Personal license** if it is not already active.
3. Locate the generated license file:
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
4. In GitHub open this repository > Settings > Secrets and variables > Actions.
5. Add these repository secrets:
   - `UNITY_LICENSE`: the full text of the `.ulf` license file.
   - `UNITY_EMAIL`: the email for the Unity account.
   - `UNITY_PASSWORD`: the Unity account password.
6. Never paste the license file, email, or password into a commit, issue, or chat message.

## Run and read the result

After the secrets are configured, every push to `main` and every pull request runs the Unity EditMode test workflow. You can also start it manually from the repository's Actions tab using **Unity validation** > **Run workflow**.

A green workflow means Unity 2022.3.8f1 opened the project, compiled the scripts, and the included smoke tests passed. It does not prove that movement, camera feel, aiming, or combat behave correctly in Play Mode. Those still require a Play Mode test on a machine running Unity.

If the workflow is red, open the failed job log and inspect the first Unity compilation or licensing error.
