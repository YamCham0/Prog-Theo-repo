# Que Boquete! mobile support

The game is designed to play in landscape on phones and tablets.

## Controls

- Swipe left or right to change lanes.
- Tap the screen or swipe up to jump.
- Keyboard controls remain available for desktop and WebGL play.

## Android build

1. Open `Prog Theo Project` with Unity `2022.3.8f1` and install Android Build Support through Unity Hub.
2. In **File > Build Settings**, select **Android** and choose **Switch Platform**.
3. Build an APK for direct device testing, or an AAB for Google Play.

The project uses IL2CPP and targets ARMv7 and ARM64 devices. Test the first build on a recent Android phone in landscape and verify lane changes, jumping, all menus, sound, and the game-over flow.

## iPhone and iPad build

Open the project on macOS with Unity `2022.3.8f1`, switch the build target to **iOS**, and export an Xcode project. Apple signing and a physical-device test are required before distribution.
