# Accessibility and functional check summary

## Checks completed

- Parsed the three root HTML documents: each has an English language declaration, one main landmark, one H1, one active navigation link, unique IDs and a skip link.
- Verified relative links and shared CSS/JavaScript paths resolve within the extracted website. Confirmed all three pages share an identical primary navigation order, exactly one current-page marker per page, and a direct DEV Community devlogs series link. Checked all major destinations are available directly from the homepage, rather than through the removed More page.
- Checked native form labels and fieldset/legend grouping.
- Calculated WCAG contrast ratios from the actual CSS colour palettes for text, links, controls and focus outlines. All tested pairs met the target ratios. The lowest tested text ratios were approximately 7.03:1 in standard light, 7.09:1 in standard dark, 12.33:1 in high-contrast light and 17.37:1 in high-contrast dark.
- Ran isolated JavaScript logic tests for default values, preference changes, saving/restoring preferences, reset, cross-tab handling, invalid values and blocked browser storage.
- JavaScript syntax check passed.
- Evaluated 768 root CSS preference combinations in an isolated source-level cascade check, including device contrast and colour theme, explicit overrides, no-attribute (no JavaScript) defaults and all text enlargement settings. The effective palette, colour scheme and text size matched expected values in every case. This is not a browser rendering test.
- Confirmed source contains a forced-colours media query without disabling the browser palette and a reduced-motion safeguard.
- Verified JavaScript retains previously stored choices, permits automatic contrast selection and resets to device/browser defaults.
- Checked the Accessibility settings page includes labelled native radio groups, explanatory help, status feedback and an accessibility issue reporting link.

## Tutorial system checks completed

- Parsed all five published pages, including the generated tutorial catalogue and example tutorial. Checked unique element IDs, one main landmark and H1 per page, consistent global navigation, relative links, step fragment targets and accessible naming references.
- Confirmed numbered links and Previous/Next destinations match the example tutorial steps; the last step links back to the catalogue. All steps are present and readable in the generated HTML without JavaScript.
- Regenerated the pages and confirmed byte-for-byte reproducibility.
- Exercised the JavaScript player with a mocked DOM: initial step, direct step link, hash/history changes, focus updates, current-step accessibility marker, invalid step and skip-link handling. This is a logic test, not an actual screen-reader test.
- Tested Markdown generation using both line arrays and single strings, semantic lists, headings, code fences, emphasis, links, quotation blocks and images. Verified a visible caption paragraph and required non-empty alternative text with a temporary PNG fixture. Tested invalid schema, malformed content fields, unsafe URLs, root-absolute and out-of-site paths, heading levels, nonexistent local link targets and anchors, remote/missing images, raw HTML escaping, new tutorial generation, reproducibility and refusal to overwrite manual files. Invalid records were rejected before changing generated files. Meaningfulness of alt text requires human review.
- Eight regression test methods (including multiple bad input cases) passed using markdown-it-py 3.0.0. Run `python -m unittest discover -s tests -v` after installing requirements. Also run `node tests/test_tutorial_player.cjs` for isolated player logic.
- Rechecked the accessibility preference logic and CSS preference combinations after integration.
- Checked the separate offline preview's internal routes, unique IDs, inline JavaScript syntax and presence of the tutorial steps. The preview uses a single document for convenience; the actual website uses separate HTML pages.

## Still to verify visually and with assistive technology

The available local browser executable was unavailable, and the remote browser could not reach the local development server. As a result, these are source and logic checks, not an end-to-end browser accessibility audit.

Use the extracted website on a local HTTP server or GitHub Pages to verify:

1. Tab through the page. The first focusable item should be the skip link. Activate it and confirm focus moves to the main content.
2. With NVDA and Firefox or Chrome, navigate by headings, landmarks and links. Make sure each setting is clearly named and that selection/change feedback is announced as expected.
3. Select Dark, High contrast, 200% text and navigate between Home and About. Confirm the chosen settings remain active after navigation and refresh.
4. Visit at mobile widths down to 320 CSS pixels; check the layout with text at 200%, browser zoom at 200% and 400%, and a device colour theme. There should be no clipped or overlapping controls.
5. In a fresh browser profile or after restoring device/browser defaults, change the OS colour scheme and increase contrast. With supported browsers, the page should update automatically, even without JavaScript. Select explicit light or dark and standard or high contrast and verify these override the automatic settings. In Windows High Contrast / forced-colours mode, system colours should still take priority.
6. Set the browser default font size larger than usual, then check 100% (browser default) as well as the additional text-size settings. Try browser zoom at 200% and 400% and text spacing adjustments (line height 1.5, paragraph spacing 2 times font size, letter spacing 0.12 em, and word spacing 0.16 em). No information or functionality should be lost.
7. Test with VoiceOver on iPhone and NVDA on Windows. Verify the native radio group names and keyboard arrow-key behaviour, live feedback, tab order and consistently visible focus. Ensure the skip link remains visible when focused. Check touch controls and avoid relying on colour alone.
8. Confirm the official logo after it has been supplied and verify the release, wiki, devlog series, GitHub source code and issue reporting links after publishing. Verify the navigation wraps at mobile widths and enlarged font sizes and links remain visible and keyboard accessible.

9. Open Tutorials and activate the sample tutorial. Use Tab, Enter, numbered step links, Previous/Next and browser Back/Forward. Verify NVDA and VoiceOver announce the new step heading and the current-step marker, and that hidden steps cannot receive focus. Try a direct link to a later step, the skip link, 200% text and 400% zoom.
10. Disable JavaScript on the actual website and confirm all steps are readable and anchors still work. Add a real screenshot using the documented Markdown image syntax and verify its alternative text, optional caption paragraph, responsive size and instructional text with assistive technology. The supplied example tutorial contains no screenshots.

The website is designed for accessibility but should not be claimed as WCAG 2.2 AA conformant until tested with assistive technology and across browsers.
