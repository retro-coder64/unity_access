"""Regression tests. Run with python -m unittest discover -s tests -v."""
import base64
import json
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[1]


class GeneratorTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.site = Path(self.temp.name) / "site"
        shutil.copytree(ROOT, self.site, ignore=shutil.ignore_patterns("__pycache__", ".venv", "venv", ".git"))
        self.data_file = self.site / "tutorials/data/getting-started.json"
        self.data = json.loads(self.data_file.read_text(encoding="utf-8"))
        self.page = self.site / "tutorials/getting-started.html"
        self.catalogue = self.site / "tutorials/index.html"
        self.data["steps"][0]["content"] = ["A paragraph."]
        # A tiny temporary PNG fixture; no example screenshot is shipped.
        image_dir = self.site / "tutorials/images"
        image_dir.mkdir(exist_ok=True)
        (image_dir / "example.png").write_bytes(base64.b64decode(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+a9x8AAAAASUVORK5CYII="
        ))

    def generate(self, ok=True):
        self.data_file.write_text(json.dumps(self.data), encoding="utf-8")
        result = subprocess.run(
            [sys.executable, str(self.site / "generate_tutorials.py")],
            capture_output=True, text=True, cwd=self.site
        )
        self.assertEqual(result.returncode == 0, ok, result.stdout + result.stderr)
        return result

    def set_content(self, content):
        self.data["steps"][0]["content"] = content

    def rendered(self):
        return self.page.read_text(encoding="utf-8")

    def test_markdown_lines_and_single_string(self):
        self.set_content([
            "**Bold** and *emphasis*.",
            "",
            "### First subheading",
            "",
            "1. First",
            "2. Second",
            "",
            "- Bullet",
            "",
            "```csharp",
            "if (x < 2) { }",
            "```",
            "",
            "[Wiki](https://github.com/retro-coder64/unity_access/wiki)",
            "",
            "> A quotation."
        ])
        self.generate()
        html = self.rendered()
        for expected in ("<strong>Bold</strong>", "<em>emphasis</em>", "<h3>First subheading</h3>",
                         "<ol>", "<ul>", '<code class="language-csharp">if (x &lt; 2) { }',
                         '>Wiki</a>', '<blockquote>'):
            self.assertIn(expected, html)
        self.set_content("Single Markdown string.\n\n**Second paragraph.**")
        self.generate()
        self.assertIn("<p><strong>Second paragraph.</strong></p>", self.rendered())

    def test_image_and_visible_caption(self):
        self.set_content(['![Camera & Light "objects"](images/example.png)', "", "A visible caption."])
        self.generate()
        self.assertIn('src="images/example.png" alt="Camera &amp; Light &quot;objects&quot;"', self.rendered())
        self.assertIn("<p>A visible caption.</p>", self.rendered())

    def test_bad_inputs_leave_generated_files_unchanged(self):
        self.generate()
        expected = (self.page.read_bytes(), self.catalogue.read_bytes())
        for bad in (
            "", [], ["", " "], [{"type": "paragraph", "text": "legacy"}],
            "![](images/example.png)", "![  ](images/example.png)",
            "![Description](images/missing.png)", "![Description](https://example.com/foo.png)",
            "![Description](images/../getting-started.html)", "# Top-level heading", "#### Skipped level",
            "### Valid first heading\n\n##### Skipped level",
            "[Missing](missing.html)", "[Bad anchor](#not-a-step)",
            "[Outside](../../outside.html)", "[Root](/index.html)",
            "[Unsafe](javascript:alert%281%29)", "[Unsafe](data:text/html,123)",
            "[Unsafe](//example.com)", "[Unsafe](%5C%5Cexample.com)",
            "[Unused reference]: https://example.org",
        ):
            with self.subTest(content=bad):
                self.set_content(bad)
                self.generate(ok=False)
                self.assertEqual((self.page.read_bytes(), self.catalogue.read_bytes()), expected)

    def test_raw_html_is_not_executed(self):
        self.set_content('<script>alert("x")</script>\n\n<img src=x onerror=alert(1)>')
        self.generate()
        html = self.rendered()
        self.assertIn("&lt;script&gt;", html)
        self.assertIn("&lt;img src=x", html)
        self.assertNotIn('<script>alert', html)
        self.assertNotIn('<img src=x', html)

    def test_local_links_and_new_tutorial_catalogue(self):
        other = {
            "schemaVersion": 2, "id": "another-tutorial", "title": "Another tutorial",
            "description": "A new tutorial.", "steps": [
                {"id": "first", "title": "First", "content": "[Home](../index.html)"}
            ]
        }
        (self.data_file.parent / "another-tutorial.json").write_text(json.dumps(other), encoding="utf-8")
        self.set_content(["[Next](#step-download)", "", "[Another tutorial](another-tutorial.html#step-first)"])
        self.generate()
        self.assertTrue((self.site / "tutorials/another-tutorial.html").is_file())
        self.assertIn('href="another-tutorial.html"', self.catalogue.read_text(encoding="utf-8"))
        self.assertIn('href="another-tutorial.html#step-first"', self.rendered())
        before = (self.page.read_bytes(), self.catalogue.read_bytes())
        self.generate()
        self.assertEqual((self.page.read_bytes(), self.catalogue.read_bytes()), before)

    def test_old_schema_rejected(self):
        self.data["schemaVersion"] = 1
        self.assertIn("schemaVersion 2", self.generate(ok=False).stderr)

    def test_manual_page_protected(self):
        self.page.write_text("Manual page", encoding="utf-8")
        self.assertIn("Refusing to overwrite", self.generate(ok=False).stderr)
        self.assertEqual(self.rendered(), "Manual page")

    def test_step_ids_and_navigation_preserved(self):
        self.generate()
        html = self.rendered()
        self.assertIn('href="#step-download"', html)
        self.assertIn('id="step-download"', html)
        self.assertIn("Previous step", html)
        self.assertIn("Next step", html)
        self.assertEqual(html.count("data-tutorial-step"), 3)
        self.assertNotIn("data-tutorial-step hidden", html)


if __name__ == "__main__":
    unittest.main()
