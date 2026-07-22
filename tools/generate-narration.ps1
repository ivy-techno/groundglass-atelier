$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Speech

$output = Join-Path $PSScriptRoot '..\outputs\groundglass-atelier-narration.wav'
$text = @'
Before one learns to draw, one learns to look.

Every generation of artists has invented new ways to see.

The artist's work does not begin with the hand. It begins in the interval between the world and the eye.

Artists over the centuries have used a variety of instruments to mediate this interval: a lens or a mirror, sometimes a frame, or a darkened chamber.

Each of these altered the conditions of attention. But none relieved the artist of their judgement.

These instruments served many purposes. They could scale a small study across a large wall mural, preserving proportion while the artist preserved intention.

And sometimes, the image appeared upon ground glass: luminous, inverted, incomplete, waiting for a human eye to bring it into focus.

The instruments changed. But the work of looking did not.

Groundglass Atelier is an augmented optical instrument for artists. It builds these historic artists' tools into a single utility.

It works not by making an image, but by asking what the artist wishes to study.

Working with an augmented reality viewer, the artist overlays the observed image directly onto their working surface, adjusting scale, proportion, position and tone, and digitally anchoring the work in place so they may move freely.

Each of the traditional instruments is within reach, but easily muted too. The Veil function, for example, allows the image to remain faintly present during work without commanding the eye.

Show Study fully restores the reference for a bright moment of comparison, then fades without disturbing the work.

Codex and GPT-5.6 helped me to develop this project, not only through code, but through architecture, critique, language, history and design.

The artistic judgement remained mine. I am excited about building on this basic proof of concept, made possible with OpenAI.

Groundglass Atelier is not an idea which stands outside artistic tradition. It belongs to the long history of instruments that have helped artists to see while leaving the act of making in human hands.

The future of creative AI is not only about making images. It is also about cultivating the attention from which great art has always grown.
'@

$synth = New-Object System.Speech.Synthesis.SpeechSynthesizer
$synth.Rate = -1
$synth.Volume = 92
$synth.SetOutputToWaveFile($output)
$synth.Speak($text)
$synth.Dispose()
Write-Output $output
