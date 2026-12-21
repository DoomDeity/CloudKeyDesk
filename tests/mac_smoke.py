"""Disposable GitHub-hosted macOS runners only. Never use a real profile."""
import os, sys, subprocess, shutil
from pathlib import Path
from tempfile import TemporaryDirectory

if sys.platform != "darwin" or os.getenv("GITHUB_ACTIONS") != "true":
    raise SystemExit("Only run in macOS Actions")
bundle = Path(sys.argv[1]).resolve()
exe = bundle / "Contents/MacOS/CloudKeyDesk"
source = bundle / "Contents/Resources/app"
for f in source.iterdir():
    assert f.read_bytes() == (Path("macos/app") / f.name).read_bytes()
result = subprocess.run([exe, "--ckrun", "--list"], check=True, capture_output=True,
                        timeout=60, text=True)
assert sum(" " in line and line.split()[0] in ("openai","deepseek","gemini","ima","token") for line in result.stdout.splitlines() if line.strip()) == 5
print("Native command-line catalog OK", flush=True)
with TemporaryDirectory() as work:
    root = Path(work)
    subprocess.run([sys.executable, "tests/testapp.py", source, root], check=True)
    testapp = root / "CloudKeyDesk.app"
    shutil.copytree(bundle, testapp, symlinks=True)
    shutil.copyfile(root / "app/main.js", testapp / "Contents/Resources/app/main.js")
    env = dict(TEST_ROOT=work, HOME=os.environ["HOME"], PATH=os.environ["PATH"], TMPDIR=work)
    for k in ["__CF_USER_TEXT_ENCODING", "LANG", "USER", "LOGNAME"]:
        if k in os.environ:
            env[k]=os.environ[k]
    result = subprocess.run([testapp / "Contents/MacOS/CloudKeyDesk"], env=env,
                            timeout=130, check=False, capture_output=True)
    summary = (root / "result.txt").read_text() if (root / "result.txt").exists() else ""
    print("Test exit", result.returncode)
    print(summary)
    assert result.returncode == 0 and "ALL_OK" in summary
