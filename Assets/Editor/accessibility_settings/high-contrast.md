# High Contrast Mode

This file defines the requirements and behaviour of the high contrast
settings provided by unity_access.

High contrast mode is intended to improve the accessibility of the
Unity Editor for developers with low vision and other visual impairments.

All implementations must follow the requirements specified in the
parent AGENTS.md and the root AGENTS.md.

## Enabling and disabling high contrast mode

The Accessibility Settings menu must contain a checkbox labelled
"Enable high contrast mode".

High contrast mode must be disabled by default on first use.

When high contrast mode is enabled, the user's previously selected
theme and customisations must be applied immediately.

If no previous theme exists, use the White on Black theme.

When high contrast mode is disabled:

- Restore the original Unity Editor appearance.
- Preserve the user's selected theme and customisations.
- Remove any high contrast styling applied by unity_access.
- Refresh all affected panels and windows.

Disabling high contrast mode must not disable unrelated accessibility
features.

## Themes

Users must be able to select a theme using an accessible drop-down
list labelled "High contrast theme".

The following themes must be available.

### White on Black

- Background colour: RGB(0, 0, 0)
- Text colour: RGB(255, 255, 255)
- Focus colour: RGB(255, 255, 255)

### Black on White

- Background colour: RGB(255, 255, 255)
- Text colour: RGB(0, 0, 0)
- Focus colour: RGB(0, 95, 204)

### Yellow on Black

- Background colour: RGB(0, 0, 0)
- Text colour: RGB(255, 255, 0)
- Focus colour: RGB(255, 255, 255)

### Green on Black

- Background colour: RGB(0, 0, 0)
- Text colour: RGB(0, 255, 0)
- Focus colour: RGB(255, 255, 255)

### Custom

The Custom theme must allow users to define their own colour
combinations.

If no custom theme has previously been saved, initialise it using
the White on Black theme.

## Theme behaviour

All built-in themes must act as starting points for customisation.

When a user modifies a built-in theme:

- Copy the current theme's values into the Custom theme.
- Apply the user's modifications to the Custom theme.
- Automatically select the Custom theme.
- Preserve the original built-in theme.

Switching between built-in themes must not overwrite the saved
Custom theme.

If customising another built-in theme would overwrite an existing
Custom theme, request accessible confirmation first.

Selecting a theme must update the preview immediately.

If high contrast mode is enabled, selecting a theme must also apply
it to all supported panels and windows immediately.

## Customisation

Users must be able to customise the following properties:

- Background colour
- Text colour
- Focus highlight colour
- Focus highlight thickness

Each colour must be configurable using three accessible numerical
input fields:

- Red
- Green
- Blue

Each RGB component must accept whole numbers between 0 and 255,
inclusive.

Each input field must have a descriptive accessible name.

For example:

- Background colour, red
- Background colour, green
- Background colour, blue
- Text colour, red
- Text colour, green
- Text colour, blue

Users must be able to enter numerical values directly without
requiring a mouse or a graphical colour picker.

A graphical colour picker may also be provided as an alternative
input method.

All theme colours must be fully opaque.

## Colour validation

The system must validate colour combinations before applying and
saving them.

The following combinations must be rejected:

- Identical background and text colours.
- Identical background and focus highlight colours.

If an invalid combination is entered, follow the safeguards
specified in AGENTS.md.

The system must also detect low-contrast colour combinations.

Use the following contrast ratios as recommended minimum values:

- Text against background: 4.5:1
- Focus highlight against adjacent colours: 3:1

If a colour combination falls below the recommended contrast ratio,
display an accessible warning.

Users must be allowed to confirm and retain a low-contrast colour
combination to accommodate their individual visual requirements,
provided the colours are not identical.

Do not display repeated warnings while the user is still entering
an RGB value.

## Interface states

High contrast mode must preserve the visual distinction between
different interface states.

These include:

- Normal controls
- Hovered controls
- Pressed controls
- Selected items
- Keyboard-focused controls
- Disabled controls
- Selected text
- Editable text fields
- Checked and unchecked checkboxes
- Expanded and collapsed elements
- Warnings and errors

Keyboard focus and selection must remain visually distinguishable
from one another.

Where dedicated colours have not been specified by the user,
derive suitable colours from the active theme while maintaining
sufficient contrast.

Do not rely exclusively on colour to communicate an interface state.

## Focus highlighting

The focus highlight must appear around the control that currently
has keyboard focus.

The highlight must:

- Follow keyboard navigation immediately.
- Remain visible against the active theme.
- Remain visible when a focused control is also selected.
- Avoid obscuring text or other control content.
- Avoid changing the position or size of existing controls.
- Respect the user's configured focus highlight thickness.

Changing the focus highlight colour must not change keyboard focus
or interfere with screen reader announcements.

## Preview panel

Provide a small visual preview panel positioned alongside the
main accessibility settings panel.

The preview must demonstrate the appearance of the currently
selected theme and customisations.

The preview must contain representative examples of:

- A text label
- A button
- A text input field
- A checkbox
- A selected list item
- A keyboard-focused control
- A disabled control
- A warning message

The preview must use the currently configured font size and
focus highlight thickness.

The preview must update immediately when a valid setting changes.

The preview must be visible even when high contrast mode is
disabled, allowing users to preview a theme before enabling it.

The preview is for visual demonstration purposes only.

It must not:

- Receive keyboard focus.
- Appear in the keyboard navigation order.
- Interrupt screen reader announcements.
- Generate additional screen reader announcements.
- Change the user's current keyboard focus.
- Contain interactive controls.
- Modify actual project data.

The preview must remain within the boundaries of the settings
window when the window is resized.

## Restoring defaults

Provide an accessible button labelled "Restore theme defaults".

This button must restore the default values of the selected
built-in theme.

When the Custom theme is selected, restore the default White on
Black colour values after receiving accessible confirmation.

Restoring theme defaults must not reset unrelated accessibility
settings.

The preview and all affected interface elements must update
immediately.

## Application scope

High contrast mode must apply consistently across all supported
Unity Editor panels, windows and controls.

Newly opened supported windows must automatically inherit the
current high contrast settings.

High contrast mode must only affect the Unity Editor interface.

It must not modify:

- GameObject properties
- Scene lighting
- Materials or shaders belonging to the project
- Textures or other project assets
- Camera rendering
- Game View rendering output
- Runtime user interfaces
- Built applications

Preserve the original colours of asset previews and rendered
scene content.

Do not permanently modify Unity's installation files or built-in
Editor resources.

## Persistence

Follow the preference storage and GUI cache requirements specified
in AGENTS.md.

The following settings must persist between Editor sessions:

- Whether high contrast mode is enabled
- The selected theme
- Custom background colour
- Custom text colour
- Custom focus highlight colour
- Focus highlight thickness

Saved settings must survive script recompilation, domain reloads
and Editor restarts.

## Acceptance criteria

The implementation is complete when:

- All built-in themes can be selected using the keyboard.
- Every theme displays the specified colours.
- Users can customise colours without using a mouse.
- Valid changes take effect immediately.
- Invalid RGB values are handled safely.
- Conflicting colour combinations are handled correctly.
- Switching themes preserves saved customisations.
- The preview updates without interrupting screen reader output.
- Keyboard focus remains visible across supported controls.
- Selected items remain distinguishable from focused items.
- Settings persist after restarting Unity.
- Disabling high contrast mode restores the original appearance.
- Existing unity_access functionality continues to operate correctly.
- No project assets or runtime rendering are modified.