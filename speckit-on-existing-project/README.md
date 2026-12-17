# Spec Kit on an Existing Project (BookNest)

The complete project from the Step By Step Coding video: adding book renewal to an app that already works.

| Folder | What it is |
|---|---|
| [`start/`](start) | The app before Spec Kit. Borrow, return, view books. 8 tests. Use this to follow along. |
| [`finished/`](finished) | The same app at the end of the video: CLAUDE.md, constitution, coding standards, spec, plan, tasks, and the renewal feature. 16 tests. |

## Download it

On the repo page choose **Code > Download ZIP**, or:

```
git clone https://github.com/StepByStepCoding/SpecKitDemo.git
```

## Run it

You need the .NET 10 SDK.

```
cd SpecKitDemo/speckit-on-existing-project/start
dotnet test
dotnet run --project src/BookNest
```

Use `finished` instead of `start` to run the completed version. Open that folder (not the repo root) in your editor, so Claude Code and Spec Kit find their files.

## Follow along

Inside `start`:

```
specify init --here --integration claude --script ps
```

Then run the commands from the video in Claude Code: `/speckit-constitution`, `/speckit-specify`, `/speckit-clarify`, `/speckit-plan`, `/speckit-tasks`, `/speckit-implement`.
