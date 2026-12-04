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

Download the archive for your platform from the [latest release](https://github.com/waitingonalice/treeview/releases/latest), extract it, and put `tv` in a folder on your `PATH`.

| Platform              | Asset                   |
| --------------------- | ----------------------- |
| macOS (Apple Silicon) | `tv-osx-arm64.tar.gz`   |
| macOS (Intel)         | `tv-osx-x64.tar.gz`     |
| Linux (x64)           | `tv-linux-x64.tar.gz`   |
| Linux (ARM64)         | `tv-linux-arm64.tar.gz` |
| Windows (x64)         | `tv-win-x64.zip`        |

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

Keep the tag in step with `<Version>` in `treeview.csproj`.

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
