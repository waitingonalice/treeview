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

The binaries are self-contained, so **you do not need .NET installed**. Download the archive for your platform from the [latest release](https://github.com/waitingonalice/treeview/releases/latest), extract it, and put `tv` in a folder on your `PATH`.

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

1. Unzip `tv-win-x64.zip`. It contains `tv.exe`.
2. Move `tv.exe` to a folder you will keep, for example `C:\Tools\tv`.
3. Add that folder to your `PATH`:
   1. Press the Windows key and search for **Edit environment variables for your account**.
   2. Select **Path** under user variables and click **Edit**.
   3. Click **New**, paste `C:\Tools\tv`, and click **OK** on every dialog.
4. Open a **new** terminal. Terminals that were already open do not see the change.
5. Check that it works:

   ```powershell
   tv --version
   tv .\ --depth 1
   ```

Windows SmartScreen may warn about an unrecognized app because the binary is unsigned. Choose **More info**, then **Run anyway**.

### Verify the download (optional)

Each release includes a `checksums.txt` file. The hash of your archive should match its line in that file:

```bash
shasum -a 256 tv-osx-arm64.tar.gz     # macOS
sha256sum tv-linux-x64.tar.gz         # Linux
```

```powershell
Get-FileHash tv-win-x64.zip -Algorithm SHA256     # Windows
```

### Update and uninstall

To update, download the new release and replace the `tv` file. To uninstall, delete it:

```bash
rm ~/.local/bin/tv        # macOS and Linux
```

On Windows, delete `tv.exe` and remove its folder from your `PATH`. Leaving a stale `PATH` entry is harmless.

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
