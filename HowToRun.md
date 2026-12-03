# How to run AndyBox

Back to **[ReadMe.md](ReadMe.md)**

## What you need

| Tool | Version |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 10 or newer | 
| [Node.js](https://nodejs.org) | 22.22 or newer |

You need the PC, the TV and the phones on the same network.

## First time only

In the `AndyBox` folder, install the website's packages:

```bash
npm install
```

Run it again whenever `package.json` changes, for example after pulling someone else's changes.

## Start it

Double-click `shortcut/AndyBox.bat`, or run this from the `AndyBox` folder:

```bash
npm start
```

This builds the website and the server, then starts the server. When it's ready it prints the address to open on the TV:

```
AndyBox is running on: ...
```

Press **Ctrl+C** to stop it.

## All the commands

Run these from the `AndyBox` folder.

| Command | What it does |
|---|---|
| `npm start` | Builds everything, then runs it on port 5000 |
| `npm run build` | Builds the website and the server, without running |
| `npm run build:ui` | Builds only the website |
| `npm run build:api` | Builds only the C# server |
| `npm run refresh` | Deletes old build output, then builds everything from scratch |
| `npm run run` | Runs the server without rebuilding. Changes since the last build aren't included. |
| `npm run dev` | Website with instant reload while you edit, on port 5173. See below. |
