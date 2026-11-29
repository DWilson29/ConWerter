# ConWerter - A tool for learning and converting CW (Morse Code)
## Introduction
ConWerter is a simple GUI tool designed to convert text into morse code, or vice versa, by either entering the dits and dahs manually or with identification of a provided sound file. 

## Installation
Releases are currently automatically released as part of the CI/CD pipeline. 

### Compilation
To compile the project, you simply need
1. .NET 10 SDK from https://dotnet.microsoft.com/en-us/download/dotnet/10.0
2. Install Avalonia UI from https://avaloniaui.net

Then you can simply compile it using `dotnet publish` to generate the executable.

### Testing
The solution contains two test projects:
- `Tests/ConWerter.UnitTests` - NUnit tests for the morse converter, audio decoder and view-model logic.
- `Tests/ConWerter.UITests` - Avalonia headless UI tests for the main window bindings and commands.

Run both suites with:

```sh
dotnet test ConWerter.slnx
```

The CI workflow runs the tests on every push and pull request before building the release artifacts.

## Roadmap
See here for more information on the state of the product https://github.com/users/DWilson29/projects/2
