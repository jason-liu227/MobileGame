# Dashline — Privacy Statement

- **Application:** Dashline
- **Package:** `com.jason.mobilegame`
- **Game version:** 0.10.0
- **Review date:** 5 December 2026
- **Platform:** Android
- **Engine:** Unity 6.6
- **Test device:** Samsung Galaxy S25 FE, Android 16 (API 36)

## Build Privacy Audit

### 1. Permissions

The installed APK was inspected using ADB. The following requested permissions were reported as granted:

| Permission | Purpose |
|---|---|
| `com.jason.mobilegame.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION` | Application-specific Android broadcast receiver protection. |
| `android.permission.INTERNET` | Network access capability declared in the audited APK; not required for gameplay. |
| `android.permission.VIBRATE` | Optional haptic feedback using Unity's `Handheld.Vibrate()`. |

No camera, microphone, location, contacts or external storage permissions appeared in the requested permissions list.

### 2. Network Calls

Dashline is an offline single-player game. Internet access is needed to download the game through an online distribution service, but is not required to launch or play the installed game.

The project-script review identified no intentional application-level network requests or automatic telemetry uploads. The developer confirms that Unity Analytics, Cloud Diagnostics and Ads are disabled and that the Flight Mode test passed. Gameplay, coin collection, upgrades, settings, pause/resume and local progress restoration operate without internet connectivity.

The INTERNET permission in the audited APK does not establish that the game transmits data.

### 3. Files Written

| Data | Storage | Purpose |
|---|---|---|
| `haptics` | Unity PlayerPrefs | Haptic preference |
| `textScale` | Unity PlayerPrefs | Text-size preference |
| `wallet_coins` | Unity PlayerPrefs | Coin balance |
| `wallet_level` | Unity PlayerPrefs | Upgrade level |
| Gameplay and performance preferences | Unity PlayerPrefs | Restore configuration |
| `telemetry.log` | `Application.persistentDataPath` | Local development telemetry |
| Development screenshots | `Application.persistentDataPath` | Testing and store asset preparation |

The application stores saves, preferences, telemetry and screenshots locally and does not automatically transmit them off the phone. Telemetry is also written to Android's diagnostic log. Development telemetry and screenshots may be manually retrieved for testing and evidence preparation; this is separate from automatic application data transmission.

### 4. Third-Party SDKs

The project uses Unity and standard Unity packages, including Input System, Adaptive Performance, TextMeshPro and rendering functionality. These are used for gameplay input, performance management, text rendering and graphics, not for intentional player-data collection or transmission.

The developer confirms that the package and service checks passed. No advertising or external analytics SDK is intentionally integrated. The simulated purchase provider does not process real payments or collect billing information.

## Google Play Data Safety Assessment

### 1. Is user data collected or shared?

Dashline does not intentionally collect player names, email addresses, contacts, location data or personal photographs. No player account or online profile is created.

Gameplay progress, settings and development telemetry are recorded locally. The game does not automatically upload player data or share it with advertising or analytics providers. Development telemetry may be manually retrieved for testing and gameplay balancing. Any such off-device collection must be considered separately when making applicable Data Safety declarations.

### 2. What types of data are stored?

- Coin balance and purchased upgrade level.
- Haptic, accessibility and gameplay configuration preferences.
- Gameplay events, including session starts, level starts, level completions, level failures and upgrade purchases.
- Gameplay statistics, application version, device model and Android operating system information.
- Development screenshots of game content.

No real payment information is collected.

### 3. Why is the data stored?

Local data supports progress restoration, player preferences, accessibility, gameplay balancing, performance testing, debugging and quality assurance. Development screenshots support testing and store asset preparation. Data is not intentionally used for advertising or player profiling.

### 4. Is data collection optional or required?

Local progress saving and active development telemetry logging occur automatically. Haptic feedback and accessibility preferences are configurable. No external data collection is required to play the game.

### 5. Is data encrypted in transit?

Encryption in transit is not applicable to data that remains entirely on the device. Dashline does not automatically transmit gameplay data to a remote server. Internet access used by an external distribution service to download the game is separate from the game's own operation.

### 6. Can users delete their data?

Users can delete locally stored game progress, preferences, telemetry and application screenshots using Android Settings > Apps > Dashline > Storage > Clear data.

Uninstalling the application normally removes its private local data, subject to Android backup and restoration behaviour. Manually exported development evidence and system diagnostic logs are managed separately.

## Verification Results

| Check | Result |
|---|---|
| Android permission audit | PASS — ADB output supplied |
| Sensitive permissions absent | PASS — ADB output supplied |
| Unity Analytics disabled | PASS |
| Cloud Diagnostics disabled | PASS |
| Unity Ads disabled | PASS |
| Flight Mode gameplay | PASS |
| Local wallet persistence and restoration | PASS |
| Local telemetry and screenshot storage | Documented |
| Third-party package audit | PASS |
| No internet required after installation | PASS |
| Simulated purchases without real payment processing | Pass - Documented |

## Conclusion

Dashline is an offline-first mobile game with local gameplay persistence and development telemetry. The developer reports that all privacy verification tests passed. No internet connection is required after the game has been downloaded and installed.

This statement records the CA3 privacy review for game version 0.10.0. The numeric Android versionCode was not supplied in the recorded ADB output, so no numeric versionCode is asserted. The permission list reflects the actual audited APK, including INTERNET. The service and offline test results are based on developer confirmation rather than independent inspection.
