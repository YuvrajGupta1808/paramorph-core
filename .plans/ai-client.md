# AI client

- Issue: none
- Status: Active, built after the [shared formats](0011-shared-formats.md)
- Started: 2027-01-01

## Goal

Core can send one question to any AI and gets one answer or a clear reason why there is none. The settings say which AI, and no AI company is named in the code (AI-7).

## Out of scope

- Parts, tries and credits. The client knows nothing about them. They are in [Changing a part in plain words](part-changes.md).
- A question to a real AI in CI. The first one needs a separate yes of the owner.
- Pictures, tools and answers that arrive word by word.

## Approach

One class in `src/Paramorph.Core/` sends one HTTPS request in the OpenAI-compatible way, called Chat Completions. Many AI companies accept it, so changing the company means changing three settings.

### Settings

| Name | Holds | Example |
| --- | --- | --- |
| `PARAMORPH_AI_ADDRESS` | The address, without `/chat/completions` at its end | `https://ai.example.invalid/v1` |
| `PARAMORPH_AI_KEY` | The key | `test-key-not-real` |
| `PARAMORPH_AI_MODEL` | The name of the model | `test-model` |

`Paramorph.Core` gets the values through the constructor and never reads the environment itself. The program that uses core reads them at its start.

- The address has to be `https`. Only `127.0.0.1` and `localhost` may use `http`, because the key would otherwise travel unprotected.
- The client does not follow a redirect, which could carry the key to another address.
- The key never goes into git, a log, an error text or a test.

### The key can change while the program runs

Some AI services take a fixed key, and others take a token that ends after an hour ([what was found](#what-the-public-documents-say)). So the client asks for the key before each request:

```csharp
/// <summary>Gives the key for the next request to the AI.</summary>
public interface IAiKeySource
{
    /// <param name="cancellationToken">Ends the wait for a new key.</param>
    /// <returns>The key, or null when there is none at the moment.</returns>
    Task<string?> ReadKeyAsync(CancellationToken cancellationToken);
}
```

Core has one version, `FixedAiKey`, which always returns the same text. A version that renews a token belongs to the program that runs online, because it depends on the host.

### The client

```csharp
/// <summary>Sends one question to an AI and returns its answer.</summary>
public interface IAiClient
{
    /// <param name="question">The instructions, the messages so far and the schema of the answer.</param>
    /// <param name="cancellationToken">Ends the wait when the person gives up.</param>
    /// <returns>The text, or the reason why there is none. A failed call is never an exception.</returns>
    Task<AiAnswer> AskAsync(AiQuestion question, CancellationToken cancellationToken);
}
```

| Status of the answer | When |
| --- | --- |
| `Answered` | Text came back |
| `Blocked` | `finish_reason` is `content_filter`, or the field `refusal` has a text |
| `CutOff` | `finish_reason` is `length` |
| `NoAnswer` | Our limit of 60 seconds, a connection that broke after sending, `500`, `502` or `504`, or an answer that is empty, unreadable or over 1 MB |
| `Refused` | There is no key, a redirect, or a `4xx` code other than `429`: a wrong or ended key, a wrong model, no money left, or a schema that this AI does not accept |
| `Unreachable` | The connection was never made, or `429` or `503`, also after the repeats |

- The request holds the model, the messages, the schema of the answer (`response_format` with `json_schema` and `strict`) and the length limit. Nothing that only one company understands is in it.
- The length limit is 8,192 tokens, with the model's own thinking included. Its field is `max_completion_tokens`.
- Two repeats, after about 1 and 4 seconds, and only for `Unreachable`. Nothing else is repeated, because it could be paid twice.
- The log gets the ID of the change, the status, the HTTP code, the time and the number of tokens. It never gets the question, the answer or the key.

### The answer is always checked

Not every AI keeps to a schema, and some ignore the field. So `Answered` only means that text came back. Whoever asked checks it against the schema with the reader from the shared formats, and treats a wrong one as a failed try.

The schema that is sent is kept simple, so that all the companies below should accept it. It has an object at the top, every field required, `null` for an absent value and no extra fields. It has no `oneOf`, `allOf`, `not` or `if`, and does not contain itself.

## What the public documents say

Read on 2027-01-01. No request was sent.

| Service | Key | Answer in the shape of a schema |
| --- | --- | --- |
| [Google Cloud](https://docs.cloud.google.com/vertex-ai/generative-ai/docs/start/openai) | Only a sign-in token of Google Cloud, which [lasts 1 hour](https://docs.cloud.google.com/vertex-ai/generative-ai/docs/migrate/openai/auth-and-credentials) by default. A fixed key is not mentioned for this way of asking | [Yes](https://docs.cloud.google.com/vertex-ai/generative-ai/docs/migrate/openai/overview), but not for a schema that contains itself |
| [Google AI Studio](https://aistudio.google.com/docs/openai) | Fixed | Yes |
| [Anthropic](https://platform.claude.com/docs/en/api/openai-sdk) | Fixed | Yes, only with `strict` |
| [Mistral](https://docs.mistral.ai/capabilities/structured_output/custom) | Fixed | Yes |
| [OpenAI](https://developers.openai.com/api/docs/guides/structured-outputs) | Fixed | Yes, for a part of JSON Schema |

For the owner's Google Cloud project:

- **Address:** `https://aiplatform.googleapis.com/v1/projects/<project>/locations/global/endpoints/openapi`. The name of the model starts with `google/`.
- **Key on the Mac:** the token that `gcloud auth application-default print-access-token` prints, put into `PARAMORPH_AI_KEY` when the program starts. After an hour the AI answers `Refused`, and the program has to be started again.
- **Key online:** a renewed token, so no key for the AI is stored there.
- **Spend limit:** a [spend cap](https://docs.cloud.google.com/billing/docs/how-to/budgets-spend-caps) on a project can pause this service for the rest of the month. It does not stop at once, and what goes over is billed.
- **Google AI Studio is another service with its own billing.** New welcome credits of Google Cloud [cannot be used there](https://aistudio.google.com/docs/billing). Its advantage is the fixed key.

Not known until the first paid requests:

- Whether Google Cloud reports a blocked and a cut answer with the same words as OpenAI. Its pages do not say.
- Whether Mistral accepts `max_completion_tokens`. Its pages were seen to name only `max_tokens`, which OpenAI calls outdated.
- How good the answers are.

## Steps

- [ ] The client, `FixedAiKey` and the tests with a fake AI, in one pull request
- [ ] After a separate yes of the owner: the first paid requests

## How it is tested

With a fake `HttpMessageHandler`, a fake clock and a fixed random source, so there is no network, no key and no cost:

- The request holds the model, the schema, the length limit and the messages in order, and goes to the address from the settings.
- One test for each row of the status table, and one for each HTTP code in it.
- An overload twice and then an answer gives `Answered` after three calls. Three times gives `Unreachable`, and there is no fourth call.
- Each case of `NoAnswer` makes one call only. A cancelled question ends at once.
- A new key from the key source is used in the next request.
- An `http` address is refused, except on the same computer. A redirect is not followed.
- An answer without text, one that is not JSON and one without `usage` cause no exception.
- The log and the errors of each test hold no part of the question, the answer or the key.

## Cost

With a price of $1.50 for a million tokens in and $7.50 for a million tokens out, thinking included. This is the [price](https://cloud.google.com/vertex-ai/generative-ai/pricing) from 2027-01-01 of the model that the owner plans to use first. The token counts are estimates, to be replaced with measured ones.

| Case | Tokens in | Tokens out | One try | Three tries |
| --- | --- | --- | --- | --- |
| A part with 60 faces | 4,000 | 2,000 | $0.021 | $0.06 |
| The largest part, 1,000 faces | 32,000 | 8,192 | $0.11 | $0.33 |

The question grows a little with each try, which the last column leaves out.

## The first paid requests

Only after a separate yes of the owner, and never in CI.

1. The owner has an account at an AI company with a spend limit and puts the three settings on the Mac.
2. Five requests through the real client: a hole, a thickness, a length, one impossible and one unclear. The result goes to the owner: what was asked, what came back, tokens and cost.

This is about $0.11 when each works at the first try. The most is about $0.55.

They are a test project, `tests/Paramorph.Core.PaidTests/`. It is not in the solution file, so `dotnet test` and CI never run it. It stops unless `PARAMORPH_ALLOW_PAID_REQUESTS` is `yes`.

## Done when

- Every test above passes in CI, and no file in `src/` names an AI company.
- After the separate yes: the same code gets an answer from the AI that the settings name.

## Decisions

- **Any AI, chosen by the settings.** Decided by the owner on 2027-01-01. It replaces a client that worked with one company only.
- **Our own request instead of a company's package.** It is one request with one answer. A package would bring the name of a company into the code, and repeats of its own.
- **One status for everything that is blocked.** The common way of asking does not say whether a question was stopped before or after the work.
- **Only the common part of each feature.** Setting how long a model thinks is left out, because companies treat that field differently.
