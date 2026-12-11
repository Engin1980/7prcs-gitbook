# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repo is

A GitBook-synced Czech-language study course (studijní opora) on C# / .NET 10. It is pure Markdown content: there is no build, lint, or test tooling. Content is published by GitBook from `master`.

## Structure

- `SUMMARY.md` is the GitBook table of contents (sections are `##`, pages are nested bullets). A page that is not listed here is not published.
- `README.md` doubles as the first page, "Představení .NET" (it is the chapter's content, not a repo readme).
- Chapters live in `basics/`, `datove-typy/`, `techniky/`, `practical/`, plus a few top-level files (`dedicnost-1.md`, `rozhrani.md`, `polymorfismus.md`). Most topics are a folder with `README.md` (základní část) and `<topic>-rozsireni.md` (rozšiřující část, nested under it in `SUMMARY.md`).
- All chapter files already exist and are registered in `SUMMARY.md`. Map the requested topic to the existing file and write into it; ask if unsure which file. Do not create new files unless asked.
- `.gitbook/assets/` holds images.
- `.instructions/` holds authoring notes and is **not published**:
  - `instructions.md` – the authoritative writing rules (tone, structure, code samples, GitBook syntax, Mermaid diagrams, image placeholders, checklist). **Read it before writing or editing chapter content.**
  - `content-notest.md` – the chapter outline (základní / rozšiřující pojmy per chapter); each outline point must become its own `##` section in the same order.
  - `example.md` – the reference for style.

## Key content rules (details in `.instructions/instructions.md`)

- Czech, formal, first person plural ("podíváme se"), continuous paragraphs, minimal bullet lists; every code sample explained in words.
- Basic part: 8–14 concepts, ends with a "Samostatné cvičení" (4–6 numbered tasks, no solutions) and a "Shrnutí" linking to the extended part. Extended part: starts with `# <Name> - Extended` and the optional-part quote, shorter, no exercises.
- Diagrams are Mermaid, never ASCII. Missing images are `TODO: obrázek – Prompt: "…"` placeholders.
- No hard-coded "latest" versions or dates; link to the official source.
- File names are lowercase ASCII slugs.
- If the assignment is unclear (scope, audience, which file), ask first rather than guess.

## Git workflow

Commits named `GITBOOK-N: ...` come from the GitBook web editor and can change pages and `SUMMARY.md`. Run `git pull` before editing. Keep `SUMMARY.md`, the outline and `README.md` consistent when chapters are added, renamed, or reordered.
