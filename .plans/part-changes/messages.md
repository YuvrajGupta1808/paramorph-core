# Messages to the app

Part of [Changing a part in plain words](../part-changes.md). The app asks and the server answers, over HTTP. Core holds the messages, and the routes are in the [plan of the server](https://github.com/YuvrajGupta1808/paramorph-server/blob/docs/part-changes-plan/.plans/part-changes.md#routes).

## The messages

Three more schemas in `schemas/`, with the same rules and the same kind of examples as the [shared formats](../0011-shared-formats.md):

| Schema | Holds |
| --- | --- |
| `part-change-start` | The person's words and the part description |
| `part-change-attempt` | The number of the try, and either a part description or one of the four problems |
| `part-change-step` | The ID of the change, the kind of step, and what belongs to it: a change request with the number of the try, a receipt, or a short text. Also `creditsLeft`, when credits are counted |

The credits left go to the app with every step, so the count on the screen is right without another request.

## Options for the link

| Option | For | Against |
| --- | --- | --- |
| 1. The app asks, the server answers (recommended) | Plain HTTP. The login, its protection and the limits of the sign-in plan work for it without change | The server has to keep the progress between two requests |
| 2. An open line (WebSocket) on which the server calls the app | The loop could wait for the app in one function | A second way to sign in and to be protected, and a broken line has to be repaired |
| 3. The local bridge that came with Chili3D | It exists | It is AGPL code, and its tools include running a program that the AI wrote, which CHG-10 forbids |

## How it is tested

Valid and invalid examples of each message, as for the other formats.
