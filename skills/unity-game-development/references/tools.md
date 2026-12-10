# Tool discovery and execution

Check actual installed commands and versions. Read their help and current official documentation before using a command. Probe without spending credits. Prefer existing tool-specific skills. Do not assume `chatgpt` exists or that a ChatGPT subscription includes API credits. Do not install or invoke unknown software automatically. Validate paths and sanitize untrusted file names. Keep logs redacted.

| Capability | Primary | Alternative / constraint |
|---|---|---|
| Unity control | Official Unity Skills (`Unity-Technologies/skills`), Unity Pipeline if installed and compatible | Editor CLI, project-specific C# Editor methods, actual interactive Player; verify support |
| New project | Unity Hub/Editor CLI with installed supported LTS | Official new-project skill; verify license/module first |
| Image generation | OpenAI installed image generation skill CLI (`scripts/image_gen.py`, inspect its current help) | Meshy image capability; built-in image tool where authorized; no invented generic ChatGPT CLI |
| 3D generation | `meshy-cli` official Meshy skill/API | No unauthorized provider substitute; existing licensed assets or temporary geometry allowed within scope |
| DCC | Blender headless or GUI | Unity import settings; do not claim Blender execution if absent |
| Visual/media | FFmpeg, image tools, screenshot/capture API | Native tool if present; video evidence requires real frames |
| Testing | Unity Test Framework, Input System test fixtures, real Player | AltTester or ML-Agents if needed and authorized |
| CI | Existing runner / GameCI | Local repeatable commands; verify Unity licensing |

Official installation guidance: https://github.com/Unity-Technologies/skills ; https://github.com/meshy-dev/meshy-cli ; https://github.com/openai/skills/blob/main/skills/.system/imagegen/SKILL.md . Do not install every tool merely because it is listed. Read upstream licenses and inspect installation steps. Use `unity pipeline install` only after checking installed CLI help, package compatibility, permission and project diff (source S03).

Example Unity command-line test invocation (verify against installed version and shell):

```sh
"$UNITY_EDITOR" -batchmode -projectPath "$PROJECT" -runTests -testPlatform EditMode -testResults "$EVIDENCE/editmode.xml" -logFile "$EVIDENCE/editmode.log"
"$UNITY_EDITOR" -batchmode -projectPath "$PROJECT" -runTests -testPlatform PlayMode -testResults "$EVIDENCE/playmode.xml" -logFile "$EVIDENCE/playmode.log"
```

Use a separate project copy or close other editors to avoid project locks. Use bounded process timeout and verify completion through XML (nonzero test count, no unexpected skipped/failures) and logs. Do not add `-quit` blindly to asynchronous test runs. Use graphics-capable execution for visual tests; `-nographics` cannot prove rendering. For builds generate a scoped Editor method using `BuildPipeline.BuildPlayer`, inspect `BuildReport.summary.result`, propagate failure and verify artifact exists. Launch exact built artifact, interact through actual input, inspect logs and live frame progression. Keep test-only bridges out of release. If interactive execution, network, license, keys or hardware are missing, report checks BLOCKED and continue applicable tasks.
