# Changing a part in plain words

- Issue: [#11](https://github.com/YuvrajGupta1808/paramorph-core/issues/11) for the change request, none for the rest
- Status: On hold since 2027-01-01
- Started: 2027-01-01

This is core's part of the work. The order across the repos is in [Core and the first AI change](https://github.com/YuvrajGupta1808/paramorph-studio/blob/docs/core-and-ai-plan/.plans/core-and-ai.md).

## Goal

Core turns a person's words and the measurements of a part into a checked change, or into an honest "no".

## Why it is on hold

The owner decided on 2027-01-01 that the AI builds new parts from words first and changes STEP files later. The operations here fit only a part that exists already. The design stays valid for later and is looked at again together with the one for building parts.

## Out of scope

- The geometry. Core knows only numbers. The app makes the change.
- The balance of the credits, which is in `paramorph-identity`.
- The checker, which will replace the quick check.
- Code from the app or from Chili3D, also not translated to C#. Core is under the MIT license and the app under the AGPL. Each pull request here says so in its description.

## Approach

| Area | What it is |
| --- | --- |
| [Change request](part-changes/change-request.md) | The changes that an AI may ask for |
| [AI loop](part-changes/ai-loop.md) | Asks, checks the answer, checks the result, and tries again up to three times |
| [Credits](part-changes/credits.md) | One call before the first question to the AI |
| [Messages to the app](part-changes/messages.md) | What the app and the server send each other |

The loop uses the [AI client](ai-client.md) and the [shared formats](0011-shared-formats.md).

## Steps

- [ ] A trial in a temporary folder: the geometry engine of the app runs in a worker. If not, the plan changes first
- [ ] The change request, the loop, the quick check, the credit call and the messages, released as version 0.2.0

## Done when

Every test that the four files name passes in CI, without a network and without a key.

## Decisions

- The browser makes the change and core decides what to change. The geometry engine already runs in the browser, so the smallest version needs no second one.
- The other decisions are in the files they belong to.
