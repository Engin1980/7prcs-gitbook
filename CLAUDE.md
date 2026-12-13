# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repo is

A GitBook-synced Czech-language study course (studijní opora) on C# / .NET 10. The course text is pure Markdown and is published by GitBook from `master`. `examples/` holds a runnable .NET project with the code samples from the chapters (see below); there is no lint or test tooling.

## Structure

- `SUMMARY.md` is the GitBook table of contents (sections are `##`, pages are nested bullets). A page that is not listed here is not published.
- Root `README.md` is just the "Intro" page. Chapter 1 lives in `basics/predstaveni-.net/`.
- Chapters live in `basics/`, `datove-typy/`, `techniky/`, `practical/`, plus a few top-level files (`dedicnost-1.md`, `rozhrani.md`, `polymorfismus.md`). Most topics are a folder with `README.md` (základní část) and `<topic>-rozsireni.md` (rozšiřující část, nested under it in `SUMMARY.md`).
- All chapter files already exist and are registered in `SUMMARY.md`. Map the requested topic to the existing file and write into it; ask if unsure which file. Do not create new files unless asked.
- `.gitbook/assets/` holds images.
- `.instructions/` holds authoring notes and is **not published**:
  - `instructions.md` – the authoritative writing rules (tone, structure, code samples, GitBook syntax, Mermaid diagrams, image placeholders, checklist). **Read it before writing or editing chapter content.**
  - `content-notest.md` – the chapter outline (základní / rozšiřující pojmy per chapter); each outline point must become its own `##` section in the same order.
  - `example.md` – the reference for style.

## Code examples (`examples/`)

`examples/Priklady.sln` contains one console project, `examples/Priklady/`, with one file per ` ```csharp ` block from the chapters: `KapNN/PrikladMM.cs`, namespace `KapNN.PrikladMM`, entry point `Priklad.Spustit()`. Chapter numbers follow `.instructions/content-notest.md` (there is no chapter 18); there is no chapter 18, and the lambda chapter ("14+" in the outline) uses the folder `Kap20`. The numbering of examples follows the order of the blocks in the chapter (basic part first, then the extended part), and the header comment of each file names the source section.

- `dotnet build examples/Priklady.sln` must report 0 errors.
- `dotnet run --project examples/Priklady` lists all examples, `dotnet run --project examples/Priklady -- 5 3` runs chapter 5, example 3. Never run all of them automatically: some read from the keyboard (3/16, 14/10, 13/1) and 17/17 downloads web pages. The runner switches to a temporary working directory so file examples do not touch the repo.
- The examples mirror the chapter snippets. When you change a snippet in a chapter, update the corresponding example file, and vice versa. Examples that continue an earlier snippet reuse its types with a `using KapNN.PrikladMM;` line or a small prologue at the start of `Spustit()`; a few shared types live in `KapNN/Spolecne.cs`.
- Do not add `.md` files under `examples/`.

## Key content rules (details in `.instructions/instructions.md`)

- Czech, formal, first person plural ("podíváme se"), continuous paragraphs, minimal bullet lists; every code sample explained in words.
- Basic part: 8–14 concepts, ends with a "Samostatné cvičení" (4–6 numbered tasks, no solutions) and a "Shrnutí" linking to the extended part. Extended part: starts with `# <Name> - Extended` and the optional-part quote, shorter, no exercises.
- Diagrams are Mermaid, never ASCII. Missing images are `TODO: obrázek – Prompt: "…"` placeholders.
- No hard-coded "latest" versions or dates; link to the official source.
- File names are lowercase ASCII slugs.
- If the assignment is unclear (scope, audience, which file), ask first rather than guess.

## Git workflow

Commits named `GITBOOK-N: ...` come from the GitBook web editor and can change pages and `SUMMARY.md`. Run `git pull` before editing. Keep `SUMMARY.md`, the outline and `README.md` consistent when chapters are added, renamed, or reordered.
