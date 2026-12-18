"""Run with python .agents/skills/changelog/scripts/test_generate.py."""
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

SCRIPT = Path(__file__).with_name("generate.py").resolve()


class ReleaseTests(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.root = Path(tmp.name)
        self.readme = self.root / "README.md"
        self.readme.write_bytes(b"# Game\r\n")
        self.git("init", "-b", "main")
        self.git("config", "user.name", "Test")
        self.git("config", "user.email", "test@example.org")
        self.git("config", "commit.gpgsign", "false")
        self.git("config", "tag.gpgsign", "false")
        self.git("commit", "--allow-empty", "-m", "Initial")
        self.git("tag", "v1.2.0")

    def git(self, *args):
        subprocess.run(["git", *args], cwd=self.root, check=True, capture_output=True)

    def generate(self, tag, success=True):
        result = subprocess.run([sys.executable, SCRIPT, tag, "main"], cwd=self.root,
                                capture_output=True, text=True)
        self.assertEqual(result.returncode == 0, success, result.stderr)
        return self.readme.read_bytes()

    def test_release(self):
        self.git("commit", "--allow-empty", "-m", "Fix <assets>")
        self.git("tag", "-a", "v1.10.0", "-m", "Release")
        content = self.generate("v1.10.0")
        self.assertTrue(content.startswith(b"# Game\r\n\r\n"))
        self.assertLess(content.index(b"v1.10.0"), content.index(b"v1.2.0"))
        self.assertEqual(content.count(b"Initial"), 1)
        self.assertIn(br"Fix \<assets\>", content)
        self.assertEqual(content, self.generate("v1.10.0"))

    def test_branch(self):
        self.git("checkout", "-b", "side")
        self.git("commit", "--allow-empty", "-m", "Side")
        self.git("tag", "v2.0.0")
        self.git("checkout", "main")
        self.git("merge", "--no-ff", "side", "-m", "Merge side")
        for tag in ("v2.0.0", "v1.2.0-rc1", "v9.9.9"):
            self.assertEqual(self.generate(tag, False), b"# Game\r\n")
        self.assertNotIn(b"v2.0.0", self.generate("v1.2.0"))

    def test_invalid_markers(self):
        broken = b"<!-- changelog:start -->"
        self.readme.write_bytes(broken)
        self.assertEqual(self.generate("v1.2.0", False), broken)


if __name__ == "__main__":
    unittest.main()
