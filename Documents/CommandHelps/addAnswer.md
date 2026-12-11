# addAnswer
survey

## Description
Records an answer to a survey question within a submission, then advances to the next question, or ends the survey if there are no more questions.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| submissionId | number | Submission Id to add the answer to. |
| questionId | number | Question Id to add the answer to. |
| answerCode | string | The option's code string. Leave as an empty string if not applicable. |
| answerText | string | Answer text. Required for open-ended questions, but accepted for both open-ended and option questions. |
