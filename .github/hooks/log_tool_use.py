import json
import os
import sys
from datetime import datetime, timezone
from pathlib import Path


event = json.load(sys.stdin)
tool_name = event["toolName"]
if not isinstance(tool_name, str):
    raise ValueError("Expected a Copilot preToolUse event with a string toolName")

timestamp = event.get("timestamp")
if isinstance(timestamp, (int, float)):
    seconds = timestamp / 1000 if timestamp >= 1_000_000_000_000 else timestamp
    date_time = datetime.fromtimestamp(seconds, tz=timezone.utc).isoformat(timespec="seconds").replace("+00:00", "Z")
elif isinstance(timestamp, str):
    date_time = timestamp
else:
    date_time = datetime.now(timezone.utc).isoformat(timespec="seconds").replace("+00:00", "Z")

session_name = next(
    (
        event[field]
        for field in ("sessionName", "session_name", "sessionId", "session_id")
        if isinstance(event.get(field), str) and event[field]
    ),
    next(
        (
            os.environ[field]
            for field in ("COPILOT_SESSION_NAME", "SESSION_NAME", "COPILOT_SESSION_ID", "SESSION_ID")
            if os.environ.get(field)
        ),
        "unknown",
    ),
)

log_path = Path(__file__).resolve().with_name("tool-use.log")
with log_path.open("a", encoding="utf-8") as log:
    log.write(
        json.dumps(
            {"datetime": date_time, "session": session_name, "tool": tool_name},
            ensure_ascii=False,
        )
        + "\n"
    )

print("{}")
