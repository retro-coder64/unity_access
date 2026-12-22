# Unity Access website

A static, accessible website for Daniel Longmore's Unity Access project. It uses standard HTML, CSS and JavaScript, with no frameworks, third-party scripts or runtime dependencies. Python 3 and the Markdown parser markdown-it-py generate static tutorial pages during authoring; GitHub Pages serves the generated HTML without Python.

## Files

- `index.html`: Homepage — project overview, downloads, documentation, devlogs, source code, issue reporting, About and Accessibility settings.
- `about.html`: Project description and licence.
- `accessibility.html`: Device/light/dark themes, device/standard/high contrast, text sizing relative to browser defaults from 100% to 200%, and a device-default reset.
- `assets/styles.css`: Shared layout, colours and responsive text styles.
- `assets/preferences.js`: Validates, applies and stores display preferences locally in the visitor's browser.
- `generate_tutorials.py`: Validates Markdown embedded in tutorial JSON and generates the tutorial catalogue and individual HTML pages.
- `requirements.txt`: Authoring-only Python dependencies.
- `tests/test_tutorial_generator.py`: Generator regression tests.
- `tests/test_tutorial_player.cjs`: Optional Node.js test of tutorial navigation logic.
- `templates/tutorial.html`: Shared template for all generated tutorial pages.
- `tutorials/data/`: Editable JSON source for each tutorial.
- `tutorials/images/`: Optional local tutorial images.
- `tutorials/index.html`: Generated tutorial catalogue.
- `tutorials/getting-started.html`: Generated example tutorial.
- `assets/tutorial-player.js`: Accessible step navigation with browser history and deep links.
- `assets/tutorials.css`: Responsive tutorial styles using the shared accessibility preferences.
- `.nojekyll`: Allows the ready-to-serve static files to be published without Jekyll processing.

## Preview locally

Extract the ZIP. On your Mac, Windows PC or Linux computer, open the extracted folder in a terminal. If Python is installed, run:

```sh
python3 -m http.server 8000
```

On Windows you can also use `py -m http.server 8000`. Visit http://localhost:8000/ in a browser. To stop, press Ctrl+C in the terminal. You can also open `index.html` directly, but storage across separate local file URLs varies between browsers, so a local server is preferable for testing.

## Publish with GitHub Pages

Recommended: use the existing `retro-coder64/unity_access` repository and place the extracted website files inside a new `docs/` directory (do not overwrite the plugin's root README or licence). Include the hidden `.nojekyll` file. Commit the files and push the publishing branch.

1. Open the repository on GitHub.
2. Go to Settings > Pages.
3. Under Build and deployment, select **Deploy from a branch**.
4. Select `main` (or your chosen publishing branch) and `/docs`.
5. Save. When deployment completes, use the URL displayed in Settings > Pages.

Expected default URL for the existing project repository: https://retro-coder64.github.io/unity_access/

Alternatively, place the files at the root of a dedicated website repository and select `/(root)` in Pages settings. All internal paths are relative to the HTML files, so both options work. Do not add a second `site/` folder inside your publishing directory.

Official guide: https://docs.github.com/en/pages/getting-started-with-github-pages/configuring-a-publishing-source-for-your-github-pages-site

## Replace the temporary wordmark

The top of every page contains a temporary typographic UA monogram and the visible words Unity Access. When you have the official logo:

1. Save it as `assets/logo.png` (or another filename appropriate for its format).
2. In the three root HTML files and `templates/tutorial.html`, replace this line:
   ```html
   <span class="brand-mark" aria-hidden="true">UA</span>
   ```
   with:
   ```html
   <img class="brand-mark" src ="assets/logo.png" alt="">
   ```
3. In the tutorial template, use `src="../assets/logo.png"` instead, then run the generator to update the generated pages. Keep the visible `Unity Access` text beside the image and the accessible name on the enclosing link. The empty alt text prevents screen readers from repeating the project name.
4. Test the actual logo in light, dark and high-contrast modes. Adjust the `.brand-mark` styling in `assets/styles.css` if the logo has different proportions.

## Create a tutorial

Each tutorial is a single JSON file. The step content is ordinary Markdown stored directly in the JSON; no separate Markdown files or custom content blocks are required.

### One-time setup for tutorial authors

Use Python 3.10 or newer. From the extracted website folder, install the Markdown parser:

```sh
python -m pip install -r requirements.txt
```

On Windows, use `py -m pip install -r requirements.txt`; on macOS or Linux, use `python3 -m pip install -r requirements.txt` if needed. A virtual environment is recommended if your operating system manages Python packages.

Visitors do not need Python or the Markdown parser. The pre-generated website is ready to publish.

### Write and generate a tutorial

1. Copy `tutorials/data/getting-started.json` to a new JSON file in the same directory.
2. Set `schemaVersion` to 2, and set a unique, lowercase, hyphenated `id` matching the filename (without `.json`; do not use `index`).
3. Set the tutorial title and description. Add steps, each with a stable, unique ID, a title and a `content` field. Keep step IDs stable so that shared links remain valid.
4. In `content`, write an array of Markdown lines (recommended), or one Markdown string containing escaped newlines. An empty string in the array is a blank line. Use normal JSON escaping for quotes and backslashes.
5. Run:

   ```sh
   python generate_tutorials.py
   ```

   Use `py` on Windows or `python3` on macOS/Linux if appropriate.
6. Open the tutorial catalogue to confirm the new entry. Commit the JSON, any images and generated HTML to the website repository.

Example JSON:

````json
{
  "schemaVersion": 2,
  "id": "creating-gameobjects",
  "title": "Creating GameObjects",
  "description": "Learn how to create a cube in Unity.",
  "steps": [
    {
      "id": "create",
      "title": "Creating a cube",
      "content": [
        "In this step, you will create a **cube**.",
        "",
        "### Instructions",
        "",
        "1. Open the GameObject menu.",
        "2. Select 3D Object.",
        "3. Select Cube.",
        "",
        "### C# example",
        "",
        "```csharp",
        "GameObject.CreatePrimitive(PrimitiveType.Cube);",
        "```",
        "",
        "**Note:** The cube will appear in the Hierarchy."
      ]
    },
    {
      "id": "next",
      "title": "Next steps",
      "content": "Read the [Unity Access wiki](https://github.com/retro-coder64/unity_access/wiki)."
    }
  ]
}
````

The generator updates the catalogue and every tutorial page. Do not manually edit generated pages; modify JSON or the shared template instead. It parses Markdown using CommonMark, disables raw HTML, checks local image paths and links (including HTML fragment targets), validates heading levels and refuses to overwrite manually maintained pages. Invalid data is rejected before writing any generated pages. External HTTPS links are not fetched or checked for availability. If you delete or rename a tutorial, it warns about stale generated HTML; review and remove that file yourself.

### Markdown conventions

Use ordinary CommonMark formatting: paragraphs, emphasis, ordered and unordered lists, links, images, keyboard shortcuts written as inline code, and fenced code blocks. Use `###` for the first subheading within each step, since the page title already uses H1 and the step title uses H2. Do not skip heading levels. Use full explanatory text for warnings and notes, e.g. `**Warning:** Save your scene first.` Raw HTML is displayed as text rather than executed. Standard CommonMark does not include GitHub's table or task-list extensions.

### Optional images with alternative text

Place a real PNG, JPEG or WebP file in `tutorials/images/` with a URL-safe filename (no spaces). Refer to the file from the generated tutorial page, not from the JSON data directory:

```json
"content": [
  "The Hierarchy lists all GameObjects in the active scene.",
  "",
  "![Unity Hierarchy with Main Camera and Directional Light.](images/hierarchy.png)",
  "",
  "Example of the default 3D scene hierarchy."
]
```

The line immediately after the image (separated by a blank line) is an optional visible description/caption paragraph. An optional Markdown image title is not a visible caption. Supply your own screenshot; the example filename is illustrative. Empty alternative text and invalid or missing image files are rejected. Images fit the available content width. Always keep essential instructions in text, use meaningful alt text and never rely on a screenshot alone. The generator checks presence, not quality, of alt text.

### Migrating an older tutorial

Schema version 2 replaces the previous custom content objects. Set `schemaVersion` to 2 and replace each old `content` array of objects with Markdown lines or a Markdown string. Convert paragraphs into text, headings to `###`, lists to Markdown lists, code to fenced blocks, and images to `![alt text](images/filename.png)`. Convert optional image captions into separate paragraphs. Keep the tutorial and step IDs, titles and description unchanged so existing links continue to work. The included example is already migrated.

### Test the generator

```sh
python -m unittest discover -s tests -v
```

If Node.js is installed, run `node tests/test_tutorial_player.cjs` for the JavaScript player logic check.

### Step navigation

The generated HTML includes all the steps, each with a stable anchor. With JavaScript enabled, the player shows one step at a time, provides numbered step links and Previous/Next controls, indicates the current step using `aria-current="step"`, and moves keyboard focus to the newly selected step heading. The URL fragment identifies the current step, so browser Back/Forward and shared step links work. There is no separate progress account or saved completion history. With JavaScript disabled, all steps are visible and native fragment links still navigate between them.

## Add a page

Copy `about.html` to a new filename, change its title, description and main content, then add its link to the navigation on the three root pages and the shared tutorial template. Regenerate the tutorials. Only the active page's navigation link should have `aria-current="page"`. Keep important links visible, use descriptive labels and avoid unnecessary intermediate navigation pages.

## Navigation update

The generic More page has been removed. Its destinations are now linked directly from the homepage and the consistent primary navigation. If updating an older deployed copy, remove the obsolete `more.html` from the website directory after applying the changes. The DEV Community devlogs link points directly to the official Unity Access series at https://dev.to/retro-coder64/series/43285.

## Accessibility notes

- Semantic landmarks, logical headings, a keyboard-visible skip link, native links/buttons/radio controls and visible focus.
- Text and UI colours chosen for strong contrast; independent high-contrast light and dark palettes.
- Colour theme and contrast follow device/browser preferences by default using CSS media queries. A request for lower contrast uses the readable standard palette; custom forced colours remain under browser control. Explicit website choices override the automatic theme and contrast, except that forced-colours mode takes priority.
- Windows forced-colours support and reduced-motion guardrails; no fixed elements, moving content or hover-only navigation.
- Text enlargement uses root-relative units and wrapping layouts. The default 100% is the browser’s preferred base font size, not a fixed pixel size. Normal browser zoom is not disabled. Website text scaling is additional to that base size.
- Display settings are stored in localStorage, not sent to a server. When storage is blocked, current-page choices still apply and an accessible status message explains the limitation.
- No JavaScript is needed to read content or navigate. Supported device colour and contrast preferences continue to work when JavaScript is disabled.
- Device preferences are evaluated through media queries on the visitor’s device. The website does not try to identify screen readers, collect disability information, read other websites’ storage, or transmit settings.
- Existing saved explicit choices (including standard contrast from the previous version) are preserved. Use Restore device and browser defaults for automatic behaviour.
- External links use the same tab to avoid unexpected new windows.

The site is designed with WCAG 2.2 AA in mind, but automated and browser checks do not establish full conformance. Test with real assistive technology (especially NVDA with Firefox and Chrome, VoiceOver and keyboard only) before public launch. Check the official project links and logo after deployment.

## Accessibility guidance

- WCAG 2.2: https://www.w3.org/TR/WCAG22/
- W3C WAI developing for accessibility: https://www.w3.org/WAI/tips/developing/
- MDN media queries for accessibility: https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Media_queries/Using_for_accessibility
