# Mouse Right-Click Guard

A lightweight Windows utility that detects and suppresses suspicious right-click events caused by faulty or worn mouse switches.

Built by Celestial Orion.

## Problem

My physical mouse occasionally generated an unwanted RIGHT-click when I clicked the LEFT mouse button. This caused unwanted Windows context menus to appear.

Instead of immediately replacing the mouse, I investigated the mouse input events and built a software workaround. This project does not repair the physical mouse.

## Why I Built It

This project came from a real daily-life hardware problem. The purpose was to:

1. Observe the actual mouse events.
2. Identify suspicious LEFT/RIGHT event combinations.
3. Intercept suspicious RIGHT-click events.
4. Prevent unwanted context menus.

## Investigation

The built-in mouse event monitor shows the order and timing of events reported by Windows. During physical testing, an observed example was:

```text
LEFT DOWN
RIGHT DOWN -- BLOCKED
LEFT UP
RIGHT UP -- BLOCKED
```

The timestamps helped show suspicious RIGHT events occurring shortly after LEFT activity. This is an observed example, not a claim that every faulty click produces exactly the same sequence. The complete example log is in `docs/testing/mouse-event-log.txt`.

## Solution

The application uses the Windows low-level mouse hook through C# P/Invoke. It observes global mouse events and blocks suspicious RIGHT-button events during the protection window around LEFT-click activity.

```text
Physical Mouse
      |
      v
Windows Mouse Input
      |
      v
Low-Level Mouse Hook
      |
      v
MouseRightClickGuard
      |
      +-----------------------+
      |                       |
  Normal event       Suspicious RIGHT event
      |                       |
      v                       v
    ALLOW                   BLOCK
```

## Features

- Low-level global mouse monitoring
- LEFT and RIGHT mouse event detection
- Suspicious RIGHT-click blocking
- Configurable protection window, 300 ms by default
- System tray application
- Guard enable/disable toggle
- Mouse event monitor
- Event statistics and timestamps
- Clean hook disposal on application exit
- Windows x64 support

## How It Works

1. The user presses LEFT.
2. The application starts or extends a short protection window.
3. If a suspicious RIGHT event occurs during that period, it is blocked.
4. Both RIGHT DOWN and the corresponding RIGHT UP are blocked.
5. Normal RIGHT clicks outside the suspicious condition are allowed.

Blocking both RIGHT DOWN and RIGHT UP is important because suppressing only one event can leave an incomplete mouse input sequence or still allow unwanted behavior in some applications.

## Technologies

- C#
- .NET 8
- Windows Forms
- Windows API
- P/Invoke
- Low-level mouse hook

## Project Structure

The project intentionally keeps a simple root-level structure:

- `Program.cs` - Application startup, system tray initialization, menu, and application lifetime.
- `MouseGuard.cs` - Low-level hook, mouse-event detection, protection logic, blocking, and statistics.
- `MonitorForm.cs` - Event monitor, timestamps, statistics, and safe event-subscription cleanup.
- `SettingsForm.cs` - Protection-window configuration form.
- `MouseRightClickGuard.csproj` - .NET 8 Windows Forms project configuration.
- `docs/testing/mouse-event-log.txt` - Example physical mouse testing log.

## Running

This is a Windows application. From the project directory, run:

```text
dotnet restore
dotnet build
dotnet run
```

The application runs in the system tray rather than opening a main window. Use the tray menu to enable or disable the guard, change the protection window, open the event monitor, or exit.

## Building a Standalone EXE

Build a self-contained single-file x64 executable with:

```text
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The output is generated in:

```text
bin/Release/net8.0-windows/win-x64/publish/
```

Generated build and publish output should not be committed to Git.

## Testing

The application was manually tested with a physical mouse. Observed behavior included normal RIGHT clicks being allowed, suspicious RIGHT clicks around LEFT-click activity being blocked, and both RIGHT DOWN and RIGHT UP being blocked for suspicious clicks. The 300 ms protection window, tray application, event monitor, and LEFT-click operation were also tested.

Example normal RIGHT-click sequence:

```text
LEFT DOWN
LEFT UP
RIGHT DOWN -- ALLOWED
RIGHT UP -- ALLOWED
```

Example suspicious RIGHT-click sequence:

```text
LEFT DOWN
RIGHT DOWN -- BLOCKED
LEFT UP
RIGHT UP -- BLOCKED
```

The full observed example is preserved in `docs/testing/mouse-event-log.txt`. Event ordering and timing can vary between devices and should not be treated as universally reproducible.

## Limitations

- This is a software workaround, not a hardware repair.
- A physically failing mouse switch should eventually be repaired or replaced.
- Detection is based on mouse event timing and behavior.
- The application cannot guarantee detection of every possible hardware failure pattern.
- Blocking behavior may need adjustment for different faulty mice.
- Low-level hooks may not suppress every kind of injected or device-specific input.

## What I Learned

This project provided practical experience with C# P/Invoke, the Windows API, low-level mouse hooks, delegates, callbacks, event-driven programming, Windows Forms, system tray applications, input interception, state management, and debugging hardware/software interaction.

## Future Improvements

Possible future improvements include:

- Adaptive detection
- Better statistics
- Configurable profiles
- A Windows startup option
- Device-specific filtering
- Improved UI
- More robust detection algorithms
