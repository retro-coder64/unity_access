# AGENTS.md

This file provides a high-level overview of the additional accessibility
settings that unity_access will offer within the Unity Editor.

These settings will include:

- High contrast mode
- Adjustable font sizes
- Focus highlighting
- Customisable high contrast modes

All implementations must follow the rules specified in the root
`AGENTS.md` file.

## High contrast mode

High contrast mode will allow developers with low vision to access
and navigate the Unity Editor more easily by improving the visual
distinction between interface elements.

Users must be able to enable, disable and customise high contrast mode.

Refer to `high-contrast.md` for the detailed requirements and
implementation instructions.

## Adjustable font sizing

The Accessibility Settings menu must include a numerical input field
that allows users to enter their preferred font size.

The selected font size must:

- Take effect immediately once a valid value has been entered.
- Be applied consistently across all supported panels and windows.
- Be applied to newly opened panels and windows.
- Persist between Unity Editor sessions.
- Allow users to restore the default font size.

Invalid font sizes must be rejected without affecting the previously
applied font size.

Changes to font sizes must not cause text to become inaccessible,
overlap other controls or prevent users from navigating the interface.

## Focus highlighting

Focus highlighting must provide a clear visual indication of the
interface element that currently has keyboard focus.

The focus highlight must:

- Follow keyboard focus as the user navigates the interface.
- Update immediately when keyboard focus changes.
- Remain visible when high contrast mode is enabled.
- Be visually distinguishable from the surrounding background.
- Be customisable by the user.

Focus highlighting must not interfere with keyboard navigation,
screen reader announcements or existing focus behaviour.

## Saving and applying settings

Accessibility settings must be stored using Unity's `EditorPrefs` API.

All preference keys must use a unique unity_access prefix to prevent
conflicts with Unity or other Editor extensions.

When a valid setting is changed:

- Apply the change immediately.
- Update or invalidate any affected cached GUI styles.
- Refresh the affected panels and windows.
- Save the updated preference using `EditorPrefs`.

Users must not be required to restart Unity, reopen the project or
manually refresh a panel for changes to take effect.

Saved accessibility settings must be loaded and applied automatically
when the Unity Editor initialises.

Settings must also be reapplied following a domain reload where
necessary.

Avoid rebuilding GUI styles or refreshing windows unnecessarily when
no settings have changed.

## Safeguards

The system must detect when a user selects:

- The same colour for the background and text.
- The same colour for the background and focus highlight.

If either conflict is detected:

- Display an accessible warning explaining the conflict.
- Restore the conflicting settings to their default values.
- Ensure the restored values are applied immediately.
- Preserve all unrelated accessibility settings.
- Ensure invalid colour combinations are not saved.

The warning must be accessible to screen reader users and must not
rely solely on visual information.

All accessibility settings must have safe default values.

Users must be able to restore the default accessibility settings
without restarting Unity.

## Accessibility Settings menu

The Accessibility Settings menu must be located within the existing
`unity_access` menu.

The menu item must be named `Accessibility Settings`.

All controls within this menu must:

- Use the existing accessible controls provided by unity_access.
- Support keyboard-only navigation.
- Provide meaningful and descriptive accessible names.
- Expose their current values to screen readers.
- Follow a logical and predictable focus order.
- Provide accessible feedback when validation fails.

The Accessibility Settings menu must remain accessible regardless
of the currently selected accessibility settings.

Refer to the relevant feature specification files for the content
and behaviour of individual settings.

## Implementation requirements

- Follow all applicable rules specified in the root `AGENTS.md`.
- Reuse existing unity_access functionality wherever possible.
- Follow the existing project architecture and coding conventions.
- Avoid duplicating existing functionality.
- Preserve existing screen reader support.
- Preserve existing keyboard shortcuts and navigation behaviour.
- Do not modify unrelated functionality.
- Do not introduce unnecessary dependencies.
- Ensure that disabling an accessibility feature restores the
  original appearance and behaviour of the affected interface.
- Ensure that accessibility settings do not modify user-created
  project assets or runtime game behaviour.