# Change request

Part of [Changing a part in plain words](../part-changes.md). Written by `core`, read by `app` and `checker`. It follows the [rules for every format](../0011-shared-formats.md#rules-for-every-format).

What the person asked for, and the operations that make it. These two are the only ones that exist:

| Operation | Fields | Covers |
| --- | --- | --- |
| `changeHole` | The hole, and a new diameter, an offset in X, Y and Z, or both | Size and place of holes |
| `setFaceDistance` | The face that stays, the face that moves, and the new distance | Thickness and length |

- A request holds either 1 to 20 `changeHole`, each for another hole, or exactly one `setFaceDistance`. So no operation changes what a later one relies on, and the order does not matter.
- "Fit the larger motor" needs five: one for the middle hole, and one with a new size and place for each of four screw holes.
- The request also lists `keep`: the faces and holes that the person wants left alone.
- It has the number of the try.
- Beside the description it says which holes are editable and which faces are movable. A hole with several diameters or a countersink is not editable: the AI can keep it but not change it.
- Each operation holds the hole or face with its position and size, not only its ID. The checker reads only files and has its own way to count faces, so an ID from the app would mean nothing there.

## How it is tested

- Valid and invalid examples, as for the other formats.
- Refused: an unknown operation, 0 and 21 operations, the same hole twice, two face distances.
- At the limit it is accepted: 20 operations.
