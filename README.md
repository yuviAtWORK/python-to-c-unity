# pyTOc — Python ⇄ C# (Unity)

Unity project that bridges C# and Python so Unity can run Python scripts and stream their output back into the game.  
The main flow is: Unity (`pythonIntegrator`) launches `python PythonScript.py`, feeds user input through `stdin`, and displays the streamed `stdout` (powered by [ollama](https://ollama.ai) / `gemma2`) in a UI Text field.

## Repository layout

```
Assets/
├── Scripts/                  # pyTOc core scripts
│   ├── pythonIntegrator.cs   # Main C# ↔ Python runner
│   ├── PythonScript.py       # Python entry point (ollama chat)
│   ├── Scene_manager.cs      # Scene / system app launcher
│   ├── Main_Menu.cs          # Selenium Edge automation example (sanitized)
│   ├── animatitons.cs        # Animator reference stub
│   ├── DropShadow.cs         # UI drop-shadow mesh effect
│   └── scroltEXT.cs          # Mouse-scroll UI scroller
├── etc/
│   ├── pyp.py                # Python fallback copy
│   └── pythonCode.txt        # Python code template
└── MusicGeneratorMain/       # Separate Unity music generator sub-project (included as-is)
```

## Scripts

### `Assets/Scripts/pythonIntegrator.cs`
MonoBehaviour that runs an external Python script as a subprocess.
- Spawns `python` with `PythonScript.py`, redirects stdin/stdout.
- Sends user input (from an `InputField`) to the Python process via stdin.
- Reads the streamed stdout line-by-line and writes it to a UI `Text` field.
- `developerMode` skips the first-time setup block.
- `Awake()` writes `pythonCode.txt` → `pyp.py` on first launch (placeholder Python/ollama template).
- `onSubmit(string text)` is the entry point called from UI.

### `Assets/Scripts/PythonScript.py`
Python script executed by `pythonIntegrator`.
- Reads `stdin`, strips whitespace.
- Calls `ollama.chat(model="gemma2", ...)` with the input as a user message.
- Streams chunks of `message['content']` to stdout with `flush=True`.

### `Assets/Scripts/etc/pyp.py` and `etc/pythonCode.txt`
Copies/templates of the same ollama chat Python snippet used for first-time setup.

### `Assets/Scripts/Scene_manager.cs`
Small utility MonoBehaviour:
- `openObjectType(string name)` — launches a system object/app via `Process.Start(name)`.
- `exit()` — calls `Application.Quit()`.

### `Assets/Scripts/Main_Menu.cs`
Example Selenium WebDriver script driving Microsoft Edge.  
⚠️ Personal paths and the phone number were replaced with placeholders before publishing — fill in your own values before running.

### `Assets/Scripts/animatitons.cs`
Stub holding a `[SerializeField] Animator animator` reference; intended for animation control.

### `Assets/Scripts/DropShadow.cs`
`BaseMeshEffect` that renders a configurable drop shadow under UI elements (color, distance, iterations, spread).

### `Assets/Scripts/scroltEXT.cs`
Moves a UI element vertically based on the mouse scroll wheel (`Input.GetAxis("Mouse ScrollWheel")`).

### `Assets/MusicGeneratorMain/`
A separate, included Unity sub-project (Procedural Music Generator) with its own `Assets/`, `ProjectSettings/`, packages, and `.sln` files. It is unrelated to the Python↔C# bridge — keep or remove it depending on your needs.

## Requirements

- Unity 2021+ (project was authored on Windows)
- Python installed and available on `PATH` (the C# code calls `python`)
- [ollama](https://ollama.ai) running with the `gemma2` model: `ollama run gemma2`
- For `Main_Menu.cs`: Selenium WebDriver NuGet packages + `msedgedriver.exe`

## Setup

1. Clone or open this folder in Unity Hub.
2. Install Python and add it to PATH.
3. Run `ollama run gemma2` (or ensure the ollama server is reachable).
4. Assign the `InputField` and `Text` references on the `pythonIntegrator` GameObject.
5. Press Play and type a message — output streams from Python/ollama into the UI.

## Deploying

This repo is linked to `https://github.com/yuviAtWORK/python-to-c-unity.git`.  
From the project root:

```bash
git remote add origin https://github.com/yuviAtWORK/python-to-c-unity.git
git branch -M main
git push -u origin main
```

## Notes

- `Library/`, `obj/`, `Logs/`, `.vs/` are ignored via `.gitignore` and should not be committed.
- `Main_Menu.cs` contains placeholder paths — do not commit real user paths or phone numbers.
