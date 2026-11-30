import json
import shutil
import subprocess
import tempfile
import unittest
from pathlib import Path


HOOK_DIR = Path(__file__).resolve().parent


class LogToolUseTests(unittest.TestCase):
    def test_configured_hook_appends_context_without_logging_arguments(self):
        config = json.loads((HOOK_DIR / "audit.json").read_text(encoding="utf-8"))
        self.assertEqual(config["version"], 1)
        command = config["hooks"]["preToolUse"][0]["command"]

        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            hooks = root / ".github" / "hooks"
            hooks.mkdir(parents=True)
            shutil.copy(HOOK_DIR / "log_tool_use.py", hooks)

            for name in ("read_file", "shell"):
                result = subprocess.run(
                    command,
                    shell=True,
                    cwd=root,
                    input=json.dumps(
                        {
                            "timestamp": 1704614400000,
                            "sessionName": "demo-session",
                            "toolName": name,
                            "toolArgs": {"secret": "private"},
                        }
                    ),
                    text=True,
                    capture_output=True,
                    check=True,
                )
                self.assertEqual(json.loads(result.stdout), {})

            self.assertEqual(
                (hooks / "tool-use.log").read_text(encoding="utf-8").splitlines(),
                [
                    '{"datetime": "2024-01-07T06:40:00Z", "session": "demo-session", "tool": "read_file"}',
                    '{"datetime": "2024-01-07T06:40:00Z", "session": "demo-session", "tool": "shell"}',
                ],
            )

    def test_invalid_event_fails_without_logging(self):
        with tempfile.TemporaryDirectory() as directory:
            script = Path(directory) / "log_tool_use.py"
            shutil.copy(HOOK_DIR / script.name, script)
            result = subprocess.run(
                ["python3", str(script)],
                input='{"toolName": 42}',
                text=True,
                capture_output=True,
            )
            self.assertNotEqual(result.returncode, 0)
            self.assertIn("toolName", result.stderr)
            self.assertFalse((script.parent / "tool-use.log").exists())


if __name__ == "__main__":
    unittest.main()
