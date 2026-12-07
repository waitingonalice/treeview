# tv

A small command-line tool that prints a directory as a colored tree.

```
tvt
├── a
│   └── b
│       └── f.txt
└── notes.md
```

## Install

The binaries are self-contained, so **you do not need .NET installed**. Download the archive for your platform from the [latest release](https://github.com/waitingonalice/treeview/releases/latest), extract it, and put `tv` in a folder on your `PATH`. Windows users can skip this and use the [one-line installer](#windows).

| Platform              | Asset                   |
| --------------------- | ----------------------- |
| macOS (Apple Silicon) | `tv-osx-arm64.tar.gz`   |
| macOS (Intel)         | `tv-osx-x64.tar.gz`     |
| Linux (x64)           | `tv-linux-x64.tar.gz`   |
| Linux (ARM64)         | `tv-linux-arm64.tar.gz` |
| Windows (x64)         | `tv-win-x64.zip`        |

Not sure which one you need? On macOS and Linux, run `uname -sm`: `Darwin arm64` is `osx-arm64`, `Darwin x86_64` is `osx-x64`, `Linux x86_64` is `linux-x64`, and `Linux aarch64` is `linux-arm64`.

### macOS and Linux

1. Extract the archive. This produces a file named `tv`:

   ```bash
   tar xzf tv-osx-arm64.tar.gz
   ```

2. Move it into a folder on your `PATH`:

   ```bash
   mkdir -p ~/.local/bin
   mv tv ~/.local/bin/tv
   ```

   Or install it for all users:

   ```bash
   sudo mv tv /usr/local/bin/tv
   ```

3. Make sure `~/.local/bin` is on your `PATH`. If it is not, add this line to `~/.zshrc` (or `~/.bashrc`) and open a new terminal:

   ```bash
   export PATH="$PATH:$HOME/.local/bin"
   ```

4. Check that it works:

   ```bash
   tv --version
   tv ./ --depth 1
   ```

Troubleshooting:

- **macOS says the developer cannot be verified.** Browser downloads are quarantined and the binary is unsigned. Remove the flag:

  ```bash
  xattr -d com.apple.quarantine ~/.local/bin/tv
  ```

  Downloading with `curl -LO <url>` instead of a browser avoids this.

- **Permission denied.** Make the file executable: `chmod +x ~/.local/bin/tv`.
- **Command not found.** Open a new terminal, or run `hash -r`. Then check that the folder is listed in `echo $PATH`.

### Windows

Run this in PowerShell. It downloads the latest release, installs `tv.exe` to `%LOCALAPPDATA%\Programs	v` and adds that folder to your user `PATH`. No administrator rights and no .NET are needed.

```powershell
irm https://raw.githubusercontent.com/waitingonalice/treeview/master/scripts/install.ps1 | iex
```

If using curl:

```powershell
curl.exe -fsSL https://raw.githubusercontent.com/waitingonalice/treeview/master/scripts/install.ps1 | powershell -NoProfile -ExecutionPolicy Bypass -Command -
```

Open a **new** terminal afterwards, then check it:

```powershell
tv --version
tv .\ --depth 1
```

### Update and uninstall

To update, download the new release and replace the `tv` file. To uninstall, delete it:

```bash
rm ~/.local/bin/tv        # macOS and Linux
```

On Windows, update by running the install command again. To uninstall, which also removes the `PATH` entry:

```powershell
irm https://raw.githubusercontent.com/waitingonalice/treeview/master/scripts/uninstall.ps1 | iex
```

## Usage

```bash
tv                  # whole tree of the current directory
tv ./src            # whole tree of ./src
tv --depth 1 ./     # only the direct children of the current directory
tv -d 2 ~/projects  # two levels deep
```

Running from source:

```bash
dotnet run -- --depth 1 ./
dotnet run -- ./src -d 2
```

## Development

```bash
dotnet restore --locked-mode   # restore exactly the versions in packages.lock.json
dotnet format                  # format the code
```

## Build from source

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet restore
dotnet run -- [path] [options]
```

The `--` separates `dotnet run`'s own arguments from the arguments passed to `tv`.

To build the binary directly:

```bash
dotnet build -c Release
./bin/Release/net10.0/tv --depth 1 ./
```

## Releasing (maintainers)

Pushing a version tag builds binaries for every platform and publishes them, with `checksums.txt`, as a GitHub Release:

```bash
git tag v1.0.0
git push origin v1.0.0
```
