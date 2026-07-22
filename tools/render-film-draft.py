from __future__ import annotations

import os
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PY_VIDEO = ROOT / "artifacts" / "python-video"
sys.path.insert(0, str(PY_VIDEO))

import imageio_ffmpeg  # type: ignore


def p(*parts: str) -> str:
    return str(ROOT.joinpath(*parts))


def existing(path: str) -> str:
    value = Path(path)
    if not value.exists():
        raise FileNotFoundError(path)
    return str(value)


slides = [
    (existing(p("docs/reference/film/script-stills/title-cards/01-groundglass-atelier.png")), 8.0, "image"),
    (existing(r"C:\Users\61406\Downloads\renaissance.mp4"), 12.0, "video"),
    (existing(r"C:\Users\61406\Downloads\old camera new goggles.mp4"), 12.0, "video"),
    (existing(r"C:\Users\61406\Downloads\claude.mp4"), 12.0, "video"),
    (existing(r"C:\Users\61406\Downloads\mural.mp4"), 12.0, "video"),
    (existing(p("docs/reference/film/script-stills/title-cards/10-ground-glass-screen-title.png")), 14.0, "image"),
    (existing(p("docs/reference/film/script-stills/title-cards/12-instrument-changes-title.png")), 10.0, "image"),
    (existing(p("docs/reference/film/script-stills/simulated/15-study-cabinet.png")), 12.0, "image"),
    (existing(p("docs/reference/film/script-stills/simulated/16-place-study.png")), 15.0, "image"),
    (existing(p("docs/reference/film/script-stills/simulated/17-veil.png")), 15.0, "image"),
    (existing(p("docs/reference/film/script-stills/simulated/18-show-study.png")), 12.0, "image"),
    (existing(p("docs/reference/film/script-stills/simulated/19-clear-view.png")), 13.0, "image"),
    (existing(p("docs/reference/film/script-stills/development/21-what-ai-did-code-capture.png")), 12.0, "image"),
    (existing(p("docs/reference/film/script-stills/simulated/22-return-through-the-lineage.png")), 14.0, "image"),
    (existing(p("docs/reference/film/script-stills/title-cards/23-groundglass-atelier-final.png")), 13.53, "image"),
]

audio = existing(p("outputs/groundglass-atelier-narration.wav"))
output = p("outputs/GroundglassAtelier-film-draft-2026-07-22.mp4")
Path(output).parent.mkdir(parents=True, exist_ok=True)

ffmpeg = imageio_ffmpeg.get_ffmpeg_exe()
command = [ffmpeg, "-y", "-hide_banner", "-loglevel", "error"]
for path, duration, kind in slides:
    if kind == "video":
        command += ["-stream_loop", "-1", "-t", f"{duration:.3f}", "-i", path]
    else:
        command += ["-loop", "1", "-t", f"{duration:.3f}", "-i", path]
audio_index = len(slides)
command += ["-i", audio]

filters = []
labels = []
for index, (_path, _duration, _kind) in enumerate(slides):
    label = f"v{index}"
    filters.append(
        f"[{index}:v]scale=1280:720:force_original_aspect_ratio=decrease,"
        f"pad=1280:720:(ow-iw)/2:(oh-ih)/2:color=0xF1E8D8,"
        f"setsar=1,fps=30,format=yuv420p[{label}]"
    )
    labels.append(f"[{label}]")
filters.append("".join(labels) + f"concat=n={len(slides)}:v=1:a=0[vout]")
command += [
    "-filter_complex", ";".join(filters),
    "-map", "[vout]", "-map", f"{audio_index}:a:0",
    "-c:v", "libx264", "-preset", "veryfast", "-crf", "23",
    "-c:a", "aac", "-b:a", "128k", "-shortest", "-movflags", "+faststart", output,
]

print("Rendering", output)
subprocess.run(command, check=True)
print(output)
