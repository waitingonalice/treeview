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

Download a prebuilt binary from the [latest release](https://github.com/waitingonalice/treeview/releases/latest). The binaries are self-contained, so **you do not need .NET installed**.

| Platform              | Asset                   |
| --------------------- | ----------------------- |
| macOS (Apple Silicon) | `tv-osx-arm64.tar.gz`   |
| macOS (Intel)         | `tv-osx-x64.tar.gz`     |
| Linux (x64)           | `tv-linux-x64.tar.gz`   |
| Linux (ARM64)         | `tv-linux-arm64.tar.gz` |
| Windows (x64)         | `tv-win-x64.zip`        |

### Verify the install

```bash
tv --version
tv --depth 1 ./
```

```powershell
Get-FileHash tv-win-x64.zip -Algorithm SHA256   # Windows
```

### Update and uninstall

To update, download the new release and replace the `tv` file. To uninstall, delete it:

```bash
rm ~/.local/bin/tv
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

## Usage

```
tv <path> [options]
```

| Argument / option    | Description                                                                     |
| -------------------- | ------------------------------------------------------------------------------- |
| `<path>`             | Directory to display. Defaults to `.` (current directory).                      |
| `-d`, `--depth <n>`  | Maximum depth to display. Omit it to show the whole tree. Must be 0 or greater. |
| `-h`, `-?`, `--help` | Show help.                                                                      |
| `--version`          | Show the version.                                                               |

### Examples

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

## Colors

| Color   | Meaning       |
| ------- | ------------- |
| Cyan    | Directory     |
| Gray    | File          |
| Magenta | Symbolic link |

## Build your own standalone binary

To build a self-contained single-file binary yourself, instead of downloading a release:

```bash
dotnet publish -c Release -r osx-arm64 --self-contained -p:PublishSingleFile=true -o dist
cp dist/tv ~/.local/bin/tv
```

Common runtime identifiers: `osx-arm64`, `osx-x64`, `linux-x64`, `linux-arm64`, `win-x64`. The binary only runs on the platform it was built for.

## Releasing (maintainers)

Pushing a version tag builds binaries for every platform and publishes them, with `checksums.txt`, as a GitHub Release:

```bash
git tag v1.0.0
git push origin v1.0.0
```

Keep the tag in step with `<Version>` in `treeview.csproj`.

## Development

```bash
dotnet restore --locked-mode   # restore exactly the versions in packages.lock.json
dotnet format                  # format the code
```
