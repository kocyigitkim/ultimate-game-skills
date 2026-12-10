# Offline validation

Run from the skill root:

```bash
python3 validation/validate.py
```

Optional previous archive for immutable-record checks:

```bash
python3 validation/validate.py /path/to/unity-game-development-v2.0.0-alpha.1.zip
```

The validator uses the Python standard library only. It checks JSON parsing, unique IDs and algorithm names, source-group IDs, chapter files, profile cross-references, workflow order, local Markdown links, reference-code presence and evaluation statuses. A nonzero exit indicates failure. It writes `evals/validation-report.json` and prints the report. When no previous archive is supplied, preservation is NOT_RUN. It does not test semantic correctness, compile C#, execute Unity, contact generation providers, or evaluate agents. Two negative controls were executed during alpha.2 packaging: an invalid mechanic ID and a duplicate algorithm ID were both rejected. See `evals/validator-negative-controls.json`.
