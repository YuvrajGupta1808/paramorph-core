# Shared formats

- Issue: #11
- Status: Active
- Started: 2027-01-01

This is the part for this repo. The whole plan is [paramorph-studio/.plans/core-and-ai/](https://github.com/YuvrajGupta1808/paramorph-studio/tree/docs/core-and-ai-plan/.plans/core-and-ai), and its file `formats.md` explains each format.

## Goal

The app, the server and the checker read and write the same formats, and a broken text is refused before any code uses it.

## Out of scope

- Measuring a part (app) and comparing two parts (checker).
- The change request. It lists the changes that an AI may ask for. The owner decided on 2027-01-01 that the AI builds new parts before it changes STEP files, so the list waits for that design. #11 stays open until it is there.

## Approach

- `schemas/` holds one JSON Schema for each format, and `geometry.schema.json` for the shapes that they share.
- `src/Paramorph.Formats/` holds the .NET types and `JsonFormat`, which reads and writes one format.
- A text passes four checks: its size, whether it is JSON, its schema, and the rules that a schema cannot express, such as "a pass has no mistake in its lists".
- Both formats fit a new part and a changed one. For a new part the previous sizes are empty.

## Steps

- [ ] The part description and the receipt in .NET, with their examples
- [ ] The TypeScript types for the app, made from the same schemas
- [ ] The change request, once the AI part is designed

## Done when

- Every valid example is the same after reading and writing. Every invalid one is refused for the reason that its name gives.
- Each .NET type has the same fields as its schema, and each list of words the same words.
- Version 0.1.0 is out.

## Decisions

- The schema is the source, and the .NET types are written by hand. Generated types have no doc comments of ours. A test compares the two.
- A problem names a place but never repeats unknown text from the file, because it may end up in a log or in front of an AI.
- The part description does not say which holes and faces can be changed. That belongs to the change request.
- Tests run on Microsoft.Testing.Platform, which xUnit 4 needs on .NET 10.
