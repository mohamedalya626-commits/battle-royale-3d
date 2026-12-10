# Validation without a Unity license

The GitHub Actions workflow named **Project integrity checks** runs automatically on pushes and pull requests. It does not need Unity installed, a Unity license, a password, or repository secrets.

It checks that core project files exist and that expected code elements for movement, aiming/camera collision, weapon fire/reload, health, animation parameters, and test-scene generation are present.

## What a green result means
The repository structure and selected source-code markers passed these checks.

## What it does NOT mean
This does not compile the project inside Unity and does not test gameplay in Play Mode. A real Unity Editor test is still required later. We will not label the Unity milestone complete based only on these source checks.

Open the repository's Actions tab and select **Project integrity checks** to view the latest result.
