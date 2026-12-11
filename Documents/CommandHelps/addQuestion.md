# addQuestion
survey

## Description
Adds a new question to an existing survey. You specify the target survey, the question's number and text, its type (single choice or open ended), and whether an answer is required.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| surveyId | number | Survey Id to add the question to. |
| questionNum | string | Question number. |
| questionText | string | Question text. |
| questionTypeId | number | Question type id; either QuestionSingleChoice = 361 or QuestionOpenEnded = 363. |
| required | boolean | Is the question required? |
