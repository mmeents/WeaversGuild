# addQuestionOption
survey

## Description
Adds a new answer option to an existing survey question. Each option has display text and a code, and can carry a score. It can also control the survey flow, either by branching to a specific next question or by ending the survey when selected (for example, on a knock-out question).

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| questionId | number | Id of the question to add the option to. |
| optionText | string | Text of the option. |
| optionCode | string | Code for the option. |
| score | number | Option score; the amount to add if this option is selected. |
| nextQuestionId | number | Id of the next question, used to branch away from the normal next question. Use zero if there is no next question. The question must be a member of the survey. |
| endsSurvey | boolean | Whether selecting this option ends the survey. Used for knock-out questions, beyond the normal ending at the last question. |
