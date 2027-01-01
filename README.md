# paramorph-core

The shared code of Paramorph: what more than one of its repos needs, written once. It is part of [Paramorph Studio](https://github.com/YuvrajGupta1808/paramorph-studio), an open-source CAD app (a program for designing parts) for single 3D parts, and a personal project by Yuvraj Gupta.

## Why it is a separate repo

Code that two repos need will live here, and will not be copied between them. A fix is then made in one place. Code from Chili3D, the app that Paramorph builds on, never goes here: it has another license and stays in `app`.

## Status

### Works today

No code yet. Apart from this README, the repo holds only shared setup files, such as the CI workflows (automatic checks on GitHub), the coding rules in `CLAUDE.md` and the template for plans.

### Planned

- The AI client. The requirement is that one change request runs from start to end on Gemini, through Google Cloud ([AI-7](https://github.com/YuvrajGupta1808/paramorph-studio/blob/develop/docs/product-requirements.md#ai-features)).
- The connection to the app.
- The retry loop: a change that fails its check goes back to the AI, up to a set number of tries ([CHG-7](https://github.com/YuvrajGupta1808/paramorph-studio/blob/develop/docs/product-requirements.md#chg-the-change-panel-stage-3)).

## Run and test

There is nothing to run or test yet. The first code brings its build and test commands in the same pull request. Until then, CI checks only [the pull request itself](https://github.com/YuvrajGupta1808/paramorph-studio/blob/develop/standards/README.md#the-pipeline).

## How it fits with the other repos

None of these connections exists yet. This is the plan:

- [agent-create](https://github.com/YuvrajGupta1808/paramorph-agent-create), [agent-rebuild](https://github.com/YuvrajGupta1808/paramorph-agent-rebuild) and [server](https://github.com/YuvrajGupta1808/paramorph-server): the repos expected to use this code.
- [app](https://github.com/YuvrajGupta1808/paramorph-app): the CAD app that the connection in this repo is for.
- [checker](https://github.com/YuvrajGupta1808/paramorph-checker): gives the result that decides whether the retry loop tries again.

The full list of repos is in [paramorph-studio](https://github.com/YuvrajGupta1808/paramorph-studio/tree/develop#repositories).

## License

MIT, as [chosen for every Paramorph repo except `app`](https://github.com/YuvrajGupta1808/paramorph-studio/blob/develop/docs/product-requirements.md#limits-to-work-within). The text is in [paramorph-studio's LICENSE](https://github.com/YuvrajGupta1808/paramorph-studio/blob/develop/LICENSE).
