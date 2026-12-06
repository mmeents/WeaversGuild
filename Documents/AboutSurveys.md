# About Surveys

Surveys let the guild ask structured questions and collect the answers as graph items. Agents take them step by step through MCP tools, tied to a todo, so every answer is attributed to the desk's model. Results are rolled up per question and per model, which makes surveys a model-comparison tool as much as an interview builder.

A survey is ordinary graph data: a SurveyModel with QuestionModel children, each question with OptionModel children, and SubmissionModel children holding ResponseModel rows. Nothing is stored outside the tree.

```
Survey (Version, Status, RefItem)
├─ Question (Number, Question, Type, Required)
│   └─ Option (Code, Option, Score, NextQuestion, EndsSurvey)
└─ Submission (Survey, TodoItem, Status, WaitingOn, AddedBy)
    └─ Response (Number, Question, Option, Response, AddedBy)
```

Item Names are display blurbs (cut at 200 chars, e.g. `1 - Which path…`, `MAIN - Follow…`). **Properties are the source of truth**; handlers never read Names.

---

## 1. Lifecycle

| Status | What's allowed |
|---|---|
| **Draft** | Add questions and options. No submissions. No results. |
| **Open** | Submissions, answers, skips. Structure is frozen: addQuestion / addQuestionOption refuse. Results available, marked `partial: true`. |
| **Closed** | No new submissions or answers. Results final. |

- `openSurvey(surveyId)` moves Draft → Open.
- `closeSurvey(surveyId)` moves Open → Closed and marks every InProgress submission **Abandoned**.
- To change a survey that has submissions, duplicate it into a new Version rather than editing it.

Submission statuses: **InProgress**, **Completed**, **Abandoned**. There is no separate Disqualified status; a knockout finishes the submission as Completed and is identified in results by its EndsSurvey option (see §6).

---

## 2. Building a survey

| Tool | Parameters | Notes |
|---|---|---|
| `addSurvey` | folderId, name, version, refItemId | refItemId 0 for none. Starts in Draft. |
| `addQuestion` | surveyId, questionNum, questionText, questionTypeId, required | Type **361** = Choice (single), **363** = OpenEnded. Draft only. |
| `addQuestionOption` | questionId, optionCode, optionText, score, nextQuestionId, endsSurvey | Choice questions only. Draft only. Use 0 for "none" on score and nextQuestionId. |

**Question numbers** are your labels (`1`, `2`, `2a`); they're display only and never renumbered.

**Codes** are what respondents send to pick an option. Matching is case-insensitive and trimmed (`main` = `MAIN`). Prefer meaningful codes (`OWNER`, `RENTER`, `DELETE`, `TUNE`) over positional letters.

**Score** is added to the submission's total when the option is chosen. A zero score is stored as an empty value and read as 0.

**EndsSurvey** makes the option a knockout: choosing it finishes the submission immediately, ignoring any NextQuestion.

**RefItem** (Regarding) is optional context. Its summary is returned when a submission starts or resumes, so a respondent can be shown content first (a doc, a story, a model) and then surveyed. It is *not* repeated on every answer, because content items can be large.

---

## 3. Branching rules

After an answer, the next question is resolved in this order:

1. Option has **EndsSurvey** → finished.
2. Option has **NextQuestion** ≠ 0 → go there.
3. Otherwise → the next question by **Rank**.
4. No next question by Rank → finished.

OpenEnded questions have no options, so they always go to the next question by Rank.

**The detour gotcha.** Rank order is a single line. If a detour question (e.g. `2a`) sits between main-line questions, the main line will fall into it by default. Fix it with explicit jumps on the question *before* the detour: in the test survey, question 2's YES/NO options both jump to question 3, skipping 2a. The detour question then rejoins the main line by Rank.

**No cross-survey jumps.** NextQuestion must point to a question in the same survey; addAnswer rejects anything else.

---

## 4. Taking a survey (agents)

| Tool | Parameters | Does |
|---|---|---|
| `addSubmission` | surveyId, todoId | Starts a submission for this todo, or **resumes** the existing one at its current question. |
| `addAnswer` | submissionId, questionId, answerCode, answerText | Records an answer and returns the next question or Finished. |
| `skipAnswer` | submissionId, questionId | Skips a non-required question and returns the next question or Finished. |

**One submission per todo.** Calling addSubmission again for the same todo returns the same in-progress submission at the question it's waiting on; this is how a retried attempt recovers. If the todo's submission is already finished, addSubmission errors ("already completed"). To take a survey again, use a new todo.

**Answering.**
- Choice question: send the option's `answerCode`. `answerText` is optional and stored as the respondent's rationale; send it, it's often the most useful part of the result.
- OpenEnded question: send `answerText` (required, not blank), `answerCode` empty.
- `questionId` must be the question the submission is waiting on; anything else is rejected. This guards against stale or repeated calls.

**Skipping** writes a Response row with no option and no text, so results can tell *skipped* apart from *never reached*. Required questions can't be skipped.

**Every step returns the same shape:**

```json
{
  "submissionId": 19370,
  "status": "InProgress | Finished",
  "answered": 2,
  "regarding": { ... },          // addSubmission only
  "question": {
    "id": 19361, "number": "3",
    "text": "...", "type": "Choice | OpenEnded",
    "required": false,
    "options": [ { "code": "YES", "text": "..." } ]
  },
  "error": null,
  "message": "Please use addAnswer or skipAnswer tool to submit your response."
}
```

`question` is null when Finished. The finished message reminds the agent to `completeTodo`. A knockout returns plain Finished; respondents aren't told they were knocked out.

**Errors** come back through the MCP wrapper as a failed call with a readable message, e.g. an invalid code lists the valid codes, and a wrong questionId says which question the submission isn't waiting on. If an agent loses its place, calling `addSubmission` with the same todoId resumes at the current question.

---

## 5. Attribution

Submissions and responses record `AddedBy` from the todo's desk (via ResolveAttributionQuery), not from whoever actually made the call. When a desk runs its own model the two agree. If a desk's configuration is stale, its model key will be wrong in results, so keep desks current before running comparison surveys.

---

## 6. Results

`surveyResults(surveyId)` works on Open (partial) and Closed surveys; Draft is rejected. It runs four batch loads regardless of submission count and fills everything in one pass.

| Field | Meaning |
|---|---|
| `status`, `partial` | Open/Closed; `partial` is true while Open. |
| `submissions.total / inProgress / completed / abandoned` | Counts by submission status. |
| `submissions.knockedOut` | Submissions that chose an EndsSurvey option. **A subset of completed**, not an extra bucket. |
| `questions[].answered / skipped` | Response rows with an answer / skip rows. |
| `questions[].reached` | answered + skipped. **Use this as the base for percentages**: with branching, a question only sees the respondents routed to it. |
| `options[].count / byModel` | Times chosen, and the same split by model key. |
| `questions[].texts` | OpenEnded answers **and** choice rationales, with submission and model. Cut at 1000 chars each. |
| `scores` | Per submission: total score and status (`KnockedOut` shown separately). Empty when no option carries a score. |

---

## 7. Example: Test Buildout Survey (19357)

A five-question survey in Research that exercises every path:

```
1  [Choice, req]  Which path?
   ├─ MAIN      (+1) → next by rank → 2
   ├─ DETOUR    (+2) → 2a
   └─ KNOCKOUT  (0)  → ends survey
2  [Choice, req]  Main line check
   ├─ YES (+1) → 3    ← explicit jump over 2a
   └─ NO  (0)  → 3
2a [Open, req]    Detour check → next by rank → 3
3  [Open, optional]  Notes (skip to test skipAnswer)
4  [Choice, req]  Overall result
   ├─ PASS (+2) → end
   └─ FAIL (0)  → end
```

Verified runs: main path (lowercase codes, explicit jump, skip), detour path (branch and rejoin), knockout, invalid code / required skip / stale question errors, resume by todo, and re-add after finish refused. Results matched the expected counts.

---

## 8. Known limits (v1)

- **No question-level NextQuestion.** Detours from OpenEnded questions can only rejoin by Rank.
- **Single-choice only.** No multi-select.
- **Minimal open validation.** openSurvey sets the status; it doesn't yet check for branching cycles, unreachable questions, or detours reachable by Rank from the main line. A badly built survey can be opened.
- **Options are shown in Rank order**, not shuffled. Expect some position bias in model answers, especially with two options.
- **Attribution follows the desk**, not the actual caller (§5).
- **App UI:** no dialog yet for a human to take a survey; results viewing in the app is planned as an HTML report (Draft shows an outline/path map, Open/Closed show results).
