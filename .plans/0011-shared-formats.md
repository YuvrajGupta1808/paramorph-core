# Shared formats

- Issue: #11
- Status: Active
- Started: 2027-01-01

## Goal

The app, the server and the checker read and write the same formats, and a broken text is refused before any code uses it.

| Format | Written by | Read by |
| --- | --- | --- |
| Part description | `app` | `core` |
| Receipt | `core` now, `checker` later | `app`, `core` |

The issue names the receipt and the change request. The part description is added, because the app has to tell core what it measured. How this plan fits with the other repos: [Core and the first AI change](https://github.com/YuvrajGupta1808/paramorph-studio/blob/develop/.plans/core-and-ai.md).

## Out of scope

- Measuring a part (app) and comparing two parts (checker).
- The change request. It lists the changes that an AI may ask for. The owner decided on 2027-01-01 that the AI builds new parts before it changes STEP files, so it waits for that design and gets a plan of its own. #11 stays open until it is there.

## Approach

### Where it goes in the repo

| Path | Holds |
| --- | --- |
| `schemas/` | One JSON Schema file (draft 2020-12) for each format. The rules of a format are written here. What a schema cannot say, or only clumsily, such as the direction of a hole, is checked in C#, and the schema names it in a description |
| `schemas/examples/<format>/valid/` and `invalid/` | Example files. The tests of every repo read the same ones |
| `src/Paramorph.Formats/` | The .NET types and the class that reads and checks a format |
| `typescript/` | The TypeScript types, generated from the schemas |
| `tests/Paramorph.Formats.Tests/` | The tests |

`Paramorph.Formats` is a project of its own. The checker needs the formats and has no use for an AI client.

### Rules for every format

- Each file holds `formatVersion` as a whole number. An unknown version is refused before anything else in the file is looked at.
- An unknown field is refused. So is a missing one, a number that is not finite, and text that is too long.
- Sizes are in millimetres, and the field name says so. Coordinates stay within ±100,000 mm, the limit of the app's preview. A face whose axis, centre or tip lies farther away is written with the kind `other`.
- No format holds a name or a text from the STEP file. Such a text could carry hidden orders to the AI.

### Part description

What the app measured. Every face and hole gets an ID, which holds for this one description only.

```json
{
    "formatVersion": 1,
    "boundingBox": { "maximumMillimetres": [60, 40, 10], "minimumMillimetres": [0, 0, 0] },
    "faces": [
        {
            "id": "face-6",
            "areaSquareMillimetres": 2252.35,
            "kind": "plane",
            "normal": [0, 0, 1],
            "pointMillimetres": [30, 20, 10]
        }
    ],
    "holes": [
        {
            "id": "hole-3",
            "axisDirection": [0, 0, 1],
            "axisPointMillimetres": [30, 20, 0],
            "depthMillimetres": 10,
            "diameterMillimetres": 10,
            "isThrough": true
        }
    ],
    "volumeCubicMillimetres": 22586.283
}
```

- At most 1,000 faces, the limit of the app's preview. At most 500 holes.
- `kind` is `cone`, `cylinder`, `other`, `plane`, `sphere` or `torus`. Each kind but `other` has the numbers that define its surface, such as axis and diameter for a cylinder.
- A hole's `axisPointMillimetres` is one end of the hole, and the hole runs from there along `axisDirection`.
- The volume is never larger than the box around the part, apart from a rounding error of one millionth.
- The list may hold several faces on one surface. Whoever compares two parts compares surfaces.
- It fits a new part as well as a changed one. Which holes and faces the AI may change is not in it. That comes with the change request.

### Receipt

```json
{
    "formatVersion": 1,
    "asked": [
        {
            "isDone": true,
            "measuredMillimetres": 12,
            "previousMillimetres": 10,
            "quantity": "diameter",
            "subject": { "hole": { "id": "hole-3" }, "kind": "hole" },
            "wantedMillimetres": 12
        }
    ],
    "checkedBy": "quickCheck",
    "kept": [{ "feature": { "hole": { "id": "hole-1" }, "kind": "hole" }, "isKept": true }],
    "sideEffects": [],
    "unexpected": [],
    "verdict": "couldNotVerify",
    "verdictReasons": ["quickCheckOnly"]
}
```

- `verdict` is `couldNotVerify`, `fail` or `pass`.
- `checkedBy` is `checker` or `quickCheck`. The schema refuses `pass` together with `quickCheck`.
- A mistake in the lists makes the verdict `fail`. A size that could not be measured is no mistake, but never a `pass`.
- A `pass` needs at least one size under `asked` or one entry under `kept`. An empty check proves nothing.
- `verdictReasons` and the lists agree. The reason for a missed size, a changed kept feature or an unexpected change is there exactly when the lists hold one, and so is `askedSizeNotMeasured` for a size that could not be measured. A `fail` names one of these three or `notOneSolid`, and `quickCheckOnly` stands only in a receipt of the quick check.
- A size counts as done exactly when it is within 0.001 mm of the wanted one. Only a position may be below zero.
- Each entry under `asked` is one size: what was wanted, what was measured and what it was before. A moved hole has one entry for each of X, Y and Z. A new part has no size before.
- `subject` is the hole, the two faces or the part that has the size. It is shown as it was before the change, and a new part as it is now.
- `quantity` is the diameter, depth or position of a hole, the distance between two flat faces, or the size of the whole part.
- Each face or hole is listed under `kept` once, and each size under `asked` once. A face, a hole or the part stands in one entry of `sideEffects` and `unexpected` only. A distance lies between two different faces.
- A feature with `isKept` true stands neither under `sideEffects` nor under `unexpected`, and it is not a hole under `asked` whose size changed by more than 0.001 mm. One with `isKept` false may stand there too, and does not have to.
- A position is that coordinate of the hole's `axisPointMillimetres`. This is the end with the smaller Z, then Y, then X, so that two writers give the same number. The direction of the hole leads away from that end, and a direction that does not is refused.
- Whether `previousMillimetres` or `measuredMillimetres` fits the shape in `subject` is not checked. How a distance or an end of a hole is measured belongs to whoever measures.
- At most 100 sizes can be asked for, which covers 20 holes with four sizes each.
- `sideEffects` holds what had to change along with it, such as a hole that got deeper in a thicker plate.
- `unexpected` holds everything else that changed, as it was before and as it is now. One without "before" is new, and one without "after" is gone. With both, they are the same kind of feature and they differ in more than their ID. A receipt with an entry there is always a `fail`. The list has room for every face and hole of two parts with nothing in common.
- The receipt has no time and no random ID, so that the same two files give the same receipt (CHK-5).

The example shortens `hole`. The real one holds its position and size too.

### .NET types

- C# records, written by hand, with the doc comments that the Dev Bible asks for. A test fails when a record and its schema do not have the same fields.
- `JsonFormat` checks the text against the schema first and only then makes the record. What a schema cannot say, such as "a direction has length 1", it checks afterwards. It returns a failed result with the most exact place that it knows, and never the text itself. For a schema problem in a text over 128 KB it names no place, because the search in a hostile text of 1 MB takes seconds. A wrong version and a broken rule still name their place.
- A part description may have 1 MB and a receipt 4 MB. Both are more than the largest true one needs.
- The check uses [Corvus.Text.Json.Validator](https://github.com/corvus-dotnet/Corvus.JsonSchema) 5.8.20 (Apache-2.0). Tried on .NET 10: it accepted a right answer and refused an extra field, an unknown operation and a diameter of 0.

### TypeScript types

- `json-schema-to-typescript` makes them from the schemas. The result is in git, and CI fails when it does not match the schemas.
- The repo gets a `package.json` at its root. The app then installs a released version straight from GitHub, such as `github:YuvrajGupta1808/paramorph-core#v0.1.0`. This needs no account at npm and no token. It is not tried yet, so the second step tries it from an empty folder before it is merged.
- The package also holds `schemas/examples/`, so the app's tests read the same files.
- This step adds one file beside the examples with the expected problem of each invalid one, which the tests of both languages read. JavaScript cannot tell `1.0` from `1`, or see a field given twice, so the app is not asked to refuse those.

## Steps

- [x] The part description and the receipt in .NET, with their examples
- [ ] The TypeScript types for the app, made from the same schemas

The next merge into `main` releases the first version, whichever step is done by then. Before that merge, the sync of the shared files has to bring the MIT `LICENSE` file.

## How it is tested

| Step | Test |
| --- | --- |
| .NET | Every valid example is read, written again and is the same. Every invalid one is refused for the reason that its name gives |
| .NET | One invalid example for each rule: unknown field, missing field, wrong version, too long, out of range, `1e999`, 1,001 faces, a `pass` from the quick check or without any check, a `pass` or `couldNotVerify` with a mistake in its lists, and a reason that the lists do not show |
| .NET | Broken letters in a name or a value, and a number that is too small to store, are refused and cause no exception |
| .NET | At the limit each list and coordinate is accepted, and one past it is refused. The same holds for each tolerance. The largest receipt with the longest numbers can be written |
| .NET | Each record has the same fields as its schema, and each list of words the same words |
| TypeScript | The generated types match the schemas, and the valid examples compile against them |

Run with `dotnet test`, and from the second step on also `npm test`.

## Done when

- Every test above passes in CI.
- The first version is released, with the `LICENSE` file in it.

## What can go wrong

- A format turns out wrong once the app uses it. Before 1.0.0 a changed format only raises the minor version, and the app and the server each stay on the version they name.
- The records and the schemas are two texts for one thing. The field test finds a difference in names, and the shared examples find one in meaning.

## Decisions

- The schema is the source, and the .NET types are written by hand. Generated types have no doc comments of ours and names that the Dev Bible does not allow. A test compares the two.
- .NET 10 can also make a schema from C# types, but it leaves out limits such as the largest diameter.
- Corvus instead of JsonSchema.Net. The ready-made package of the latter asks some users for a [maintenance fee](https://feed.nuget.org/packages/JsonSchema.Net/9.3.0/License).
- A problem names a place but never repeats unknown text from the file, because it may end up in a log or in front of an AI.
- The part description does not say which holes and faces can be changed. That belongs to the change request.
- Tests run on Microsoft.Testing.Platform, which xUnit 4 needs on .NET 10.
