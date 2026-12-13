
<div align="center">

# Pino

**A little life alongside yours.**

An unofficial Windows desktop companion for [pinos.world](https://pinos.world).

![Pino Desktop Companion](docs/media/pino-hero.png)

![Platform](https://img.shields.io/badge/platform-Windows%20x64-0078D4)
![Version](https://img.shields.io/badge/version-0.1.0-BDA2F3)
![License](https://img.shields.io/badge/license-MIT-green)
![Made with](https://img.shields.io/badge/made%20with-love-ff91a4)

[Download Pino](../../releases/latest) · [Visit Pino's World](https://pinos.world)

</div>

## Meet Pino

Life on your desktop doesn't have to be lonely.

Pino brings a little piece of his wonderful virtual world into yours. He wanders across your desktop, shares his thoughts, explores his town, enjoys the occasional coffee and settles down to sleep when his day is over.

His activities are synchronised with his world in real time through the public pinos.world API. When he walks there, he walks here. When he rests there, he rests here.

There are no tasks to complete, levels to unlock or responsibilities to manage. Just a little companion getting on with his life whilst you get on with yours.

![Pino walking and resting](docs/media/pino-demo.gif)

## Features

### A little life of his own

- Live synchronisation with Pino's world.
- Ten original character animations.
- Posture-aware animation transitions.
- Autonomous desktop movement.
- Live activity and thought bubbles.
- Sleeping, walking, eating, exploring and more.

![Pino sharing his thoughts](docs/media/pino-thought-bubble.png)

### Make yourself comfortable

- Drag Pino anywhere on your desktop.
- Choose from four companion sizes.
- Enable or disable autonomous movement.
- Show or hide thought bubbles.
- Toggle always-on-top behaviour.
- Hide Pino whenever you need some space.
- Multi-monitor and high-DPI display support.
- Automatic restoration of your preferences and desktop position.
- Optional launch at Windows sign-in.

### Looked after, too

- Automatic update checks.
- User-approved update installation.
- Efficient incremental updates.
- Automatic restart following an update.
- Graceful handling of temporary API interruptions.
- Single-instance protection. (*One Pino is lovely. An entire colony might be a bit much.*)

## Download and installation

Pino is free to use, it would be ridiculous for me to charge xD

1. Visit the [latest release](../../releases/latest).
2. Download the Windows setup executable.
3. Run the installer.
4. Say hello to your new desktop companion.

Pino includes the required .NET runtime, so there is no need to install additional software.

### System requirements

| Requirement | Details |
| --- | --- |
| Operating system | Windows 10 or Windows 11 |
| Architecture | 64-bit (x64) |
| Internet connection | Required for live synchronisation and updates |
| Additional dependencies | None |

The application is currently unsigned. Windows SmartScreen may therefore display a publisher or reputation warning during installation.

Only download Pino from this repository's official release page.

## Using Pino

Pino is designed to be unobtrusive.

You can drag him around your desktop, or simply leave him to wander independently.

His settings are accessible through the Windows system tray, where you can control his visibility, size, movement, thought bubbles, startup behaviour and updates.

Your preferences are automatically stored locally and restored when Pino next launches.

## Updates

Pino checks for updates when launched and periodically throughout the day.

When a new version becomes available, you will be asked whether you would like to install it.

Updates are delivered through GitHub Releases using [Velopack](https://velopack.io/), with incremental downloads where available.

Your existing preferences and desktop position are retained during updates.

You can also manually check for updates from the system tray.

## Privacy

Pino is designed to be lightIight and respectful of your privacy.

- No account or registration is required.
- No advertising, Ill... Apart from the fact that its a walking Kiwi-advert for pinos.world xD.
- No application telemetry has been implemented.
- No personal information is intentionally collected by the companion.
- Preferences are stored locally on your device.

The application communicates with pinos.world to retrieve Pino's public state and with GitHub to check for and download application updates.

These external services may process standard connection information in accordance with their own policies.

Local preferences are stored at:

`%LOCALAPPDATA%\Pino\settings.json`

## Built with

- C#
- .NET 10
- Windows Presentation Foundation (WPF)
- Windows Forms interoperability
- Blender
- Velopack
- The public pinos.world API

## Building from source

The application source code is available in this repository.

Development requires the .NET 10 SDK on Windows.

The original character model, generated animation sprites and character-derived branding are separate from the application source code and are subject to their respective rights and permissions.

These assets are not covered by the MIT licence for the application code.

Additional authorised assets are required to build and run the complete companion.

## About

<div align="center">

![About Pino](docs/media/pino-about-window.png)

</div>

## Creator Consent and Respect for the Original Project

Pino Desktop is an independently developed, non-commercial fan project created out of genuine appreciation for pinos.world and its creator.

I have contacted the developer of pinos.world to seek consent for the public distribution of this companion, including the use of the original character model, animations and character-derived artwork.

I recognise that public accessibility of these assets does not constitute permission to redistribute them, and I do not claim ownership of the original character or its associated intellectual property.

Should the original developer express any concerns or request that this project be withdrawn, I will respect their wishes, cease public distribution and remove this repository and its associated releases from public view.

This project exists to celebrate Pino, not to compete with, commercialise or undermine the original project.

## Acknowledgements

[pinos.world](https://pinos.world).

The original Pino character, his virtual world, activities and thoughts belong to the original project.

Pino Desktop is not affiliated with, endorsed by or officially maintained by the original project.

## Licence

The original application source code is licensed under the [MIT License](LICENSE).

Third-party character assets, animations, branding and other materials are not included under that licence. Please refer to [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for further information.

---

<div align="center">

Made with curiosity, care and an unreasonable fondness for a little white kiwi.

**A little life alongside yours.**

</div>
